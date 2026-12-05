using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single tax rate.</summary>
public class TaxRateResponse
{
    /// <summary>The tax rate from the response.</summary>
    [JsonProperty("tax_rates")]
    public TaxRate? TaxRates { get; set; }
}
