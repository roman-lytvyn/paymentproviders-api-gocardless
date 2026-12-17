using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single customer bank account.</summary>
public class CustomerBankAccountResponse
{
    /// <summary>The customer bank account from the response.</summary>
    [JsonProperty("customer_bank_accounts")]
    public CustomerBankAccount? CustomerBankAccounts { get; set; }
}
