using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single creditor bank account.</summary>
public class CreditorBankAccountResponse
{
    /// <summary>The creditor bank account from the response.</summary>
    [JsonProperty("creditor_bank_accounts")]
    public CreditorBankAccount? CreditorBankAccounts { get; set; }
}
