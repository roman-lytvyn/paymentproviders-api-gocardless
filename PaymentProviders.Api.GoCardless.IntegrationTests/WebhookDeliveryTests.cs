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

	private async Task<GoCardlessEvent> WaitForAsync(string resourceType, string action, string resourceId)
	{
		var delivery = await _inbox.WaitForAsync(candidate => Find(candidate.Text, resourceType, action, resourceId) != null,
			Delivery, $"{resourceType} {action} of {resourceId}");

		var verifier = new GoCardlessWebhookVerifier(GoCardlessTestConfig.WebhookSecret!);
		Assert.That(verifier.Verify(delivery.Header("webhook-signature"), delivery.Text), Is.True, "The signature of the delivery does not match.");
		return Find(delivery.Text, resourceType, action, resourceId)!;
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
