using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this BillingRequestMandateRequest</summary>
public class BillingRequestMandateRequestLinks
{
    /// <summary>(Optional) ID of the mandate that was created from this mandate request. this mandate request.</summary>
    [JsonProperty("mandate")]
    public string? Mandate { get; set; }
}
