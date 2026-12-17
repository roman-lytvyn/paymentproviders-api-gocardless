using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a payout item taxis resource.</summary>
public class PayoutItemTaxis
{
    /// <summary>The amount of tax applied to a fee in fractional currency; the lowest denomination for the currency (e.g. pence in GBP, cents in EUR), to one decimal place.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>ISO 4217 currency code. Currently "AUD", "CAD", "DKK", "EUR", "GBP", "NZD", "SEK" and "USD" are supported.</summary>
    /// <seealso cref="PayoutItemTaxisCurrency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The amount of tax to be paid out to the tax authorities in fractional currency; the lowest denomination for the currency (e.g. pence in GBP, cents in EUR), to one decimal place.</summary>
    [JsonProperty("destination_amount")]
    public string? DestinationAmount { get; set; }

    /// <summary>ISO 4217 code for the currency in which tax is paid out to the tax authorities of your tax jurisdiction. Currently “EUR” for French merchants and “GBP” for British merchants.</summary>
    [JsonProperty("destination_currency")]
    public string? DestinationCurrency { get; set; }

    /// <summary>The exchange rate for the tax from the currency into the destination currency.</summary>
    [JsonProperty("exchange_rate")]
    public string? ExchangeRate { get; set; }

    /// <summary>The unique identifier created by the jurisdiction, tax type and version</summary>
    [JsonProperty("tax_rate_id")]
    public string? TaxRateId { get; set; }
}
