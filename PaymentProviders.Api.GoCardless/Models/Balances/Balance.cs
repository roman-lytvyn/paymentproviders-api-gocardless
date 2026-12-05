using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a balance resource.</summary>
public class Balance
{
    /// <summary>The total amount in the balance, defined as the sum of all debits subtracted from the sum of all credits, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Type of the balance. Could be one of</summary>
    /// <seealso cref="BalanceBalanceType"/>
    [JsonProperty("balance_type")]
    public string? BalanceType { get; set; }

    /// <summary>ISO 4217 currency code. Currently "AUD", "CAD", "DKK", "EUR", "GBP", "NZD", "SEK" and "USD" are supported.</summary>
    /// <seealso cref="BalanceCurrency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Dynamic timestamp recording when this resource was last updated.</summary>
    [JsonProperty("last_updated_at")]
    public string? LastUpdatedAt { get; set; }

    /// <summary>Resources linked to this Balance.</summary>
    [JsonProperty("links")]
    public BalanceLinks? Links { get; set; }
}
