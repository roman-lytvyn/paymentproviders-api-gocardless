using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of currency exchange rates.</summary>
public class CurrencyExchangeRateListResponse
{
    /// <summary>The list of currency exchange rates from the response.</summary>
    [JsonProperty("currency_exchange_rates")]
    public List<CurrencyExchangeRate>? CurrencyExchangeRates { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
