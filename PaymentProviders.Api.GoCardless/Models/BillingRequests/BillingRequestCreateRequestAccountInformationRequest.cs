using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

public class BillingRequestCreateRequestAccountInformationRequest
{
    /// <summary>ISO 3166-1 alpha-2 code.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>List of scopes for the account information request</summary>
    [JsonProperty("scopes")]
    public List<string>? Scopes { get; set; }
}
