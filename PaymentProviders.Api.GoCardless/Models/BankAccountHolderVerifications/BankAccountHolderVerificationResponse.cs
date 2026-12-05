using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single bank account holder verification.</summary>
public class BankAccountHolderVerificationResponse
{
    /// <summary>The bank account holder verification from the response.</summary>
    [JsonProperty("bank_account_holder_verifications")]
    public BankAccountHolderVerification? BankAccountHolderVerifications { get; set; }
}
