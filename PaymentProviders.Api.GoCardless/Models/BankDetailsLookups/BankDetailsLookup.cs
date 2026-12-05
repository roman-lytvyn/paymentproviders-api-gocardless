using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a bank details lookup resource.</summary>
public class BankDetailsLookup
{
    /// <summary>The name of the bank with which the account is held (if available).</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>ISO 9362 SWIFT BIC of the bank with which the account is held.</summary>
    [JsonProperty("bic")]
    public string? Bic { get; set; }

    /// <summary>The result of the payer name verification check performed during the lookup. <c>null</c> if no check was performed.</summary>
    /// <seealso cref="BankDetailsLookupPayerNameVerificationResult"/>
    [JsonProperty("payer_name_verification_result")]
    public string? PayerNameVerificationResult { get; set; }
}
