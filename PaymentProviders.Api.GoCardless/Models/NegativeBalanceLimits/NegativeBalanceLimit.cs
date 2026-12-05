using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a negative balance limit resource.</summary>
public class NegativeBalanceLimit
{
    /// <summary>The limit amount in pence (e.g. 10000 for a -100 GBP limit).</summary>
    [JsonProperty("balance_limit")]
    public long? BalanceLimit { get; set; }

    /// <summary>Fixed timestamp, recording when this limit was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>ISO 4217 currency code. Currently "AUD", "CAD", "DKK", "EUR", "GBP", "NZD", "SEK" and "USD" are supported.</summary>
    /// <seealso cref="NegativeBalanceLimitCurrency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Unique identifier, beginning with "NBL".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Resources linked to this NegativeBalanceLimit.</summary>
    [JsonProperty("links")]
    public NegativeBalanceLimitLinks? Links { get; set; }
}
