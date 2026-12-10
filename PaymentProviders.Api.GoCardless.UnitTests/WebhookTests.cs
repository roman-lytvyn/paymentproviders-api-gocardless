using System.Security.Cryptography;
using System.Text;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Webhooks;

namespace PaymentProviders.Api.GoCardless.UnitTests;

public class WebhookTests
{
	private const string Body =
		"""{"events":[{"id":"EV1","resource_type":"payments","action":"confirmed","links":{"payment":"PM123"}}],"meta":{"webhook_id":"WB1"}}""";

	private static string Sign(string secret, string content)
	{
		using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
		return Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(content))).ToLowerInvariant();
	}

	[Test]
	public void AcceptsTheSignatureOfAnyActiveSecret()
	{
		var verifier = new GoCardlessWebhookVerifier("new-secret", "old-secret");

		Assert.That(verifier.Verify(Sign("new-secret", Body), Body), Is.True);
		Assert.That(verifier.Verify(Sign("old-secret", Body), Body), Is.True);
	}

	[Test]
	public void RefusesAnotherSecretOrAChangedBody()
	{
		var verifier = new GoCardlessWebhookVerifier("test-secret");

		Assert.That(verifier.Verify(Sign("other-secret", Body), Body), Is.False);
		Assert.That(verifier.Verify(Sign("test-secret", Body), Body + " "), Is.False);
		Assert.That(verifier.Verify(null, Body), Is.False);
		Assert.That(verifier.Verify(Sign("test-secret", Body), null), Is.False);
	}

	[Test]
	public void ReadsTheEvents()
	{
		var webhook = GoCardlessWebhookVerifier.Parse(Body);

		Assert.That(webhook.Meta!.WebhookId, Is.EqualTo("WB1"));
		Assert.That(webhook.Events, Has.Count.EqualTo(1));
		Assert.That(webhook.Events[0].ResourceType, Is.EqualTo(GoCardlessEventResourceType.Payments));
		Assert.That(webhook.Events[0].Action, Is.EqualTo("confirmed"));
		Assert.That(webhook.Events[0].Links!.Payment, Is.EqualTo("PM123"));
	}

	[Test]
	public void NeedsASecret()
	{
		Assert.Throws<ArgumentException>(() => new GoCardlessWebhookVerifier(""));
	}

	[Test]
	public void ReadsSeveralEventsAndKeepsTimestampsAsText()
	{
		var body = """{"events":[{"id":"EV1","created_at":"2024-05-01T10:00:00.123Z","resource_type":"mandates","action":"active","links":{"mandate":"MD1"}},{"id":"EV2","resource_type":"payments","action":"created","links":{"payment":"PM1"}}],"meta":{"webhook_id":"WB2"}}""";

		var webhook = GoCardlessWebhookVerifier.Parse(body);

		Assert.That(webhook.Events.Select(e => e.Id), Is.EqualTo(new[] { "EV1", "EV2" }));
		Assert.That(webhook.Events[0].CreatedAt, Is.EqualTo("2024-05-01T10:00:00.123Z"));
		Assert.That(webhook.Events[0].Action, Is.EqualTo(GoCardlessEventActions.Active));
		Assert.That(webhook.Events[1].Action, Is.EqualTo(GoCardlessEventActions.Created));
		Assert.That(webhook.Meta!.WebhookId, Is.EqualTo("WB2"));
	}

	[Test]
	public void ReadsAWebhookWithoutEvents()
	{
		var webhook = GoCardlessWebhookVerifier.Parse("""{"meta":{"webhook_id":"WB3"}}""");

		Assert.That(webhook.Events, Is.Empty);
	}
}
