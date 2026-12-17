using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this CreditorBankAccount</summary>
public class CreditorBankAccountLinks
{
    /// <summary>ID of the creditor that owns this bank account.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }
}
