using Newtonsoft.Json;
using PaymentProviders.Api.GoCardless.Models;

namespace PaymentProviders.Api.GoCardless.Webhooks;

/// <summary>A webhook: one request of GoCardless carries a list of events.</summary>
[JsonConverter(typeof(GoCardlessWebhookConverter))]
public class GoCardlessWebhook
{
	/// <summary>The events; the <c>Action</c> of each is one of <see cref="GoCardlessEventActions"/>.</summary>
	[JsonProperty("events")]
	public List<GoCardlessEvent> Events { get; set; } = new();

	[JsonProperty("meta")]
	public GoCardlessWebhookMeta? Meta { get; set; }
}

/// <summary>Information about a webhook itself.</summary>
public class GoCardlessWebhookMeta
{
	/// <summary>Identifier of the webhook, as used by <c>Webhooks.GetAsync</c> and <c>Webhooks.RetryAsync</c>.</summary>
	[JsonProperty("webhook_id")]
	public string? WebhookId { get; set; }
}
