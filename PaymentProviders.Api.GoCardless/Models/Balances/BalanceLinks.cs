using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this Balance</summary>
public class BalanceLinks
{
    /// <summary>ID of the associated creditor.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }
}
