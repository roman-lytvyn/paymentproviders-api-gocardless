using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class BankAccountHolderVerificationCreateRequestLinks
{
    /// <summary>The ID of the bank account to verify, e.g. "BA123".</summary>
    [JsonProperty("bank_account")]
    public string? BankAccount { get; set; }
}
