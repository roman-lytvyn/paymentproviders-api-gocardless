using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this BillingRequestWithActionBankAuthorisations</summary>
public class BillingRequestWithActionBankAuthorisationsLinks
{
    /// <summary>ID of the billing request against which this authorisation was created.</summary>
    [JsonProperty("billing_request")]
    public string? BillingRequest { get; set; }

    /// <summary>ID of the institution against which this authorisation was created.</summary>
    [JsonProperty("institution")]
    public string? Institution { get; set; }
}
