using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this BillingRequestWithActionBillingRequestsMandateRequest</summary>
public class BillingRequestWithActionBillingRequestsMandateRequestLinks
{
    /// <summary>(Optional) ID of the mandate that was created from this mandate request. this mandate request.</summary>
    [JsonProperty("mandate")]
    public string? Mandate { get; set; }
}
