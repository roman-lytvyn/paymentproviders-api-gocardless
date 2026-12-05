using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a bank account holder verification resource.</summary>
public class BankAccountHolderVerification
{
    /// <summary>The actual account name returned by the recipient's bank, populated only in the case of a partial match.</summary>
    [JsonProperty("actual_account_name")]
    public string? ActualAccountName { get; set; }

    /// <summary>The unique identifier for the bank account holder verification resource, e.g. "BAHV123".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Result of the verification, could be one of</summary>
    /// <seealso cref="BankAccountHolderVerificationResult"/>
    [JsonProperty("result")]
    public string? Result { get; set; }

    /// <summary>The status of the bank account holder verification.</summary>
    /// <seealso cref="BankAccountHolderVerificationStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Type of the verification that has been performed eg. Confirmation of Payee</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
