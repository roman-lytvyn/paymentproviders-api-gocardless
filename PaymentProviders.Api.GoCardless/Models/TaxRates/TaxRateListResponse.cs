using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of tax rates.</summary>
public class TaxRateListResponse
{
    /// <summary>The list of tax rates from the response.</summary>
    [JsonProperty("tax_rates")]
    public List<TaxRate>? TaxRates { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
