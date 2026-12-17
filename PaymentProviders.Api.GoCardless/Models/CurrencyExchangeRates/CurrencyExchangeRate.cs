using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a currency exchange rate resource.</summary>
public class CurrencyExchangeRate
{
    /// <summary>The exchange rate from the source to target currencies provided with up to 10 decimal places.</summary>
    [JsonProperty("rate")]
    public string? Rate { get; set; }

    /// <summary>Source currency</summary>
    [JsonProperty("source")]
    public string? Source { get; set; }

    /// <summary>Target currency</summary>
    [JsonProperty("target")]
    public string? Target { get; set; }

    /// <summary>Time at which the rate was retrieved from the provider.</summary>
    [JsonProperty("time")]
    public string? Time { get; set; }
}
