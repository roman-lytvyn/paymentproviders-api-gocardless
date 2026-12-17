using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single webhook.</summary>
public class WebhookResponse
{
    /// <summary>The webhook from the response.</summary>
    [JsonProperty("webhooks")]
    public Webhook? Webhooks { get; set; }
}
