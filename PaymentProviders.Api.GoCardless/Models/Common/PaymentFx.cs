using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a payment fx resource.</summary>
public class PaymentFx
{
    /// <summary>Estimated rate that will be used in the foreign exchange of the <c>amount</c> into the <c>fx_currency</c>. This will vary based on the prevailing market rate until the moment that it is paid out. Present only before a resource is paid out. Has up to 10 decimal places.</summary>
    [JsonProperty("estimated_exchange_rate")]
    public string? EstimatedExchangeRate { get; set; }

    /// <summary>Rate used in the foreign exchange of the <c>amount</c> into the <c>fx_currency</c>. Present only after a resource is paid out. Has up to 10 decimal places.</summary>
    [JsonProperty("exchange_rate")]
    public string? ExchangeRate { get; set; }

    /// <summary>Amount that was paid out in the <c>fx_currency</c> after foreign exchange. Present only after the resource has been paid out.</summary>
    [JsonProperty("fx_amount")]
    public long? FxAmount { get; set; }

    /// <summary>ISO 4217 code for the currency in which amounts will be paid out (after foreign exchange). Currently "AUD", "CAD", "DKK", "EUR", "GBP", "NZD", "SEK" and "USD" are supported. Present only if payouts will be (or were) made via foreign exchange.</summary>
    /// <seealso cref="PaymentFxFxCurrency"/>
    [JsonProperty("fx_currency")]
    public string? FxCurrency { get; set; }
}
