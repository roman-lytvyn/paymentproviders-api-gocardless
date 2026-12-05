using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of subscriptions.</summary>
public class SubscriptionListResponse
{
    /// <summary>The list of subscriptions from the response.</summary>
    [JsonProperty("subscriptions")]
    public List<Subscription>? Subscriptions { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
