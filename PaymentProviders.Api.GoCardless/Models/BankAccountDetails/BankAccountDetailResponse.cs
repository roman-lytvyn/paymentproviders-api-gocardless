using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single bank account detail.</summary>
public class BankAccountDetailResponse
{
    /// <summary>The bank account detail from the response.</summary>
    [JsonProperty("bank_account_details")]
    public BankAccountDetail? BankAccountDetails { get; set; }
}
