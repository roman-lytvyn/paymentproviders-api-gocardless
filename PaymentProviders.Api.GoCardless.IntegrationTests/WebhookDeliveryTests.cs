using PaymentProviders.Api.GoCardless.Webhooks;

namespace PaymentProviders.Api.GoCardless.IntegrationTests;

/// <summary>
/// Real webhooks GoCardless sends for the resources the tests create. GoCardless has no API to register a webhook
/// endpoint, so the endpoint of the sandbox account must already point to a channel of the webhook inbox, see
/// <see cref="WebhookInbox"/> and <see cref="GoCardlessTestConfig"/>. Skipped when the channel or the secret of that
/// endpoint is not configured. Every delivery is checked against its signature as well as read.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(5);

	private WebhookInbox _inbox = null!;

	[SetUp]
	public async Task Connect()
	{
		if (!WebhookInbox.IsConfigured || GoCardlessTestConfig.WebhookChannel == null || GoCardlessTestConfig.WebhookSecret == null)
			Assert.Ignore("Set WEBHOOK_INBOX_URL, WEBHOOK_INBOX_TOKEN, GOCARDLESS_WEBHOOK_CHANNEL and GOCARDLESS_WEBHOOK_SECRET to receive real deliveries.");
		_ = Api;
		_inbox = await WebhookInbox.ConnectToChannelAsync(GoCardlessTestConfig.WebhookChannel);
	}

	[TearDown]
	public async Task Disconnect()
	{
		if (_inbox != null)
			await _inbox.DisposeAsync();
	}

	[Test]
	public async Task CreatedMandate_SendsMandateCreated()
	{
		var mandateId = await CreateNewMandateAsync();

		var received = await WaitForAsync(GoCardlessEventResourceType.Mandates, GoCardlessEventActions.Created, mandateId);

		Assert.That(received.Links!.Mandate, Is.EqualTo(mandateId));
	}

	[Test]
	public async Task ActivatedMandate_SendsMandateActive()
	{
		var mandateId = await CreateNewMandateAsync();
		await SimulateAsync("mandate_activated", mandateId);

		var received = await WaitForAsync(GoCardlessEventResourceType.Mandates, GoCardlessEventActions.Active, mandateId);

		Assert.That(received.Links!.Mandate, Is.EqualTo(mandateId));
	}

	[Test]
	public async Task ConfirmedPayment_SendsPaymentConfirmed()
	{
		var mandateId = await CreateNewMandateAsync();
		await SimulateAsync("mandate_activated", mandateId);
		var paymentId = await CreatePaymentAsync(mandateId);
		await SimulateAsync("payment_confirmed", paymentId);

		var received = await WaitForAsync(GoCardlessEventResourceType.Payments, GoCardlessEventActions.Confirmed, paymentId);

		Assert.That(received.Links!.Payment, Is.EqualTo(paymentId));
	}

	/// <summary>The scenarios of the simulator that are played on a fresh mandate, with the event each one causes.</summary>
	private static readonly (string Scenario, string Action)[] MandateScenarios =
	{
		("mandate_failed", GoCardlessEventActions.Failed),
		("mandate_expired", GoCardlessEventActions.Expired),
		("mandate_transferred", GoCardlessEventActions.Transferred),
		("mandate_transferred_with_resubmission", GoCardlessEventActions.Transferred)
	};

	/// <summary>The scenarios of the simulator that are played on a fresh payment, with the event each one causes.</summary>
	private static readonly (string Scenario, string Action)[] PaymentScenarios =
	{
		("payment_failed", GoCardlessEventActions.Failed),
		("payment_submitted", GoCardlessEventActions.Submitted),
		("payment_paid_out", GoCardlessEventActions.PaidOut),
		("payment_charged_back", GoCardlessEventActions.ChargedBack),
		("payment_chargeback_settled", GoCardlessEventActions.ChargebackSettled),
		("payment_late_failure", GoCardlessEventActions.Failed),
		("payment_late_failure_settled", GoCardlessEventActions.LateFailureSettled)
	};

	[TestCaseSource(nameof(MandateScenarioCases))]
	public async Task MandateScenario_SendsItsEvent(string scenario, string action)
	{
		var mandateId = await CreateNewMandateAsync();
		await SimulateAsync(scenario, mandateId);

		var received = await WaitForAsync(GoCardlessEventResourceType.Mandates, action, mandateId);

		Assert.That(received.Links!.Mandate, Is.EqualTo(mandateId));
	}

	[TestCaseSource(nameof(PaymentScenarioCases))]
	public async Task PaymentScenario_SendsItsEvent(string scenario, string action)
	{
		var mandateId = await CreateNewMandateAsync();
		await SimulateAsync("mandate_activated", mandateId);
		var paymentId = await CreatePaymentAsync(mandateId);
		await SimulateAsync(scenario, paymentId);

		var received = await WaitForAsync(GoCardlessEventResourceType.Payments, action, paymentId);

		Assert.That(received.Links!.Payment, Is.EqualTo(paymentId));
	}

	public static IEnumerable<TestCaseData> MandateScenarioCases() => MandateScenarios.Select(c => new TestCaseData(c.Scenario, c.Action).SetName($"MandateScenario_{c.Scenario}"));

	public static IEnumerable<TestCaseData> PaymentScenarioCases() => PaymentScenarios.Select(c => new TestCaseData(c.Scenario, c.Action).SetName($"PaymentScenario_{c.Scenario}"));

	private async Task<GoCardlessEvent> WaitForAsync(string resourceType, string action, string resourceId)
	{
		var delivery = await _inbox.WaitForAsync(candidate => Find(candidate.Text, resourceType, action, resourceId) != null,
			Delivery, $"{resourceType} {action} of {resourceId}");

		var verifier = new GoCardlessWebhookVerifier(GoCardlessTestConfig.WebhookSecret!);
		Assert.That(verifier.Verify(delivery.Header("webhook-signature"), delivery.Text), Is.True, "The signature of the delivery does not match.");
		var received = Find(delivery.Text, resourceType, action, resourceId)!;
		Assert.That(received.Details?.Cause, Is.Not.Null.And.Not.Empty, "The details of the event carry no cause.");
		Assert.That(received.Details!.Origin, Is.Not.Null.And.Not.Empty, "The details of the event carry no origin.");
		return received;
	}

	private static GoCardlessEvent? Find(string body, string resourceType, string action, string resourceId)
	{
		try
		{
			return GoCardlessWebhookVerifier.Parse(body).Events?.FirstOrDefault(e =>
				e.ResourceType == resourceType && e.Action == action &&
				(e.Links?.Mandate == resourceId || e.Links?.Payment == resourceId));
		}
		catch (Exception ex) when (ex is Newtonsoft.Json.JsonException or ArgumentException)
		{
			return null;
		}
	}
}
