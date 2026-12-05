using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Creates an Institution object and attaches it to the Billing Request</summary>
public class BillingRequestSelectInstitutionRequest
{
    /// <summary>ISO 3166-1 alpha-2 code. The country code of the institution. If nothing is provided, institutions with the country code 'GB' are returned by default.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The unique identifier for this institution</summary>
    [JsonProperty("institution")]
    public string? Institution { get; set; }
}
