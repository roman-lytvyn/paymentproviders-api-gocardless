using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this BillingRequestSubscriptionRequest</summary>
public class BillingRequestSubscriptionRequestLinks
{
    /// <summary>(Optional) ID of the subscription that was created from this subscription request.</summary>
    [JsonProperty("subscription")]
    public string? Subscription { get; set; }
}
