using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single subscription.</summary>
public class SubscriptionResponse
{
    /// <summary>The subscription from the response.</summary>
    [JsonProperty("subscriptions")]
    public Subscription? Subscriptions { get; set; }
}
