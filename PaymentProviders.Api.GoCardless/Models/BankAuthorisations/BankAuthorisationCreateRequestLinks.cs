using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class BankAuthorisationCreateRequestLinks
{
    /// <summary>ID of the billing request against which this authorisation was created.</summary>
    [JsonProperty("billing_request")]
    public string? BillingRequest { get; set; }
}
