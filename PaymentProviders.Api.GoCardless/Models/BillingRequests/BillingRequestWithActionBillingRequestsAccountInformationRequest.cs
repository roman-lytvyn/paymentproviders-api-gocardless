using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request with action billing requests account information request resource.</summary>
public class BillingRequestWithActionBillingRequestsAccountInformationRequest
{
    /// <summary>ISO 3166-1 alpha-2 code.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }
}
