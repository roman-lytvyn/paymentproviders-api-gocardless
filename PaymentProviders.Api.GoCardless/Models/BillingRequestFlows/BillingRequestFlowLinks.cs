using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this BillingRequestFlow</summary>
public class BillingRequestFlowLinks
{
    /// <summary>ID of the billing request against which this flow was created.</summary>
    [JsonProperty("billing_request")]
    public string? BillingRequest { get; set; }
}
