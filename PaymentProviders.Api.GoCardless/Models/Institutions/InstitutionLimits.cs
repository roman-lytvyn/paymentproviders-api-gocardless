using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a institution limit resource.</summary>
public class InstitutionLimits
{
    /// <summary>Daily limit details for this institution, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR). The 'limits' property is only available via an authenticated request with a generated access token</summary>
    [JsonProperty("daily")]
    public Dictionary<string, string>? Daily { get; set; }

    /// <summary>Single transaction limit details for this institution, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR). The 'limits' property is only available via an authenticated request with a generated access token</summary>
    [JsonProperty("single")]
    public Dictionary<string, string>? Single { get; set; }
}
