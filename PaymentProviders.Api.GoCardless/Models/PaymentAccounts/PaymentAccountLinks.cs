using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this PaymentAccount</summary>
public class PaymentAccountLinks
{
    /// <summary>ID of the creditor that owns this bank account.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }
}
