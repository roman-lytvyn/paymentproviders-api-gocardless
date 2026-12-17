using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of webhooks.</summary>
public class WebhookListResponse
{
    /// <summary>The list of webhooks from the response.</summary>
    [JsonProperty("webhooks")]
    public List<Webhook>? Webhooks { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
