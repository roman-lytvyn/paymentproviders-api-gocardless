using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class CreditorBankAccountCreateRequestLinks
{
    /// <summary>ID of the creditor that owns this bank account.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }
}
