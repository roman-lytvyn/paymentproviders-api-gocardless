using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this BillingRequestWithActionBillingRequestsSubscriptionRequest</summary>
public class BillingRequestWithActionBillingRequestsSubscriptionRequestLinks
{
    /// <summary>(Optional) ID of the subscription that was created from this subscription request.</summary>
    [JsonProperty("subscription")]
    public string? Subscription { get; set; }
}
