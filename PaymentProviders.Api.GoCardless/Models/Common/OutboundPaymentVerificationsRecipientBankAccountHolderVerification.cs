using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a outbound payment verifications recipient bank account holder verification resource.</summary>
public class OutboundPaymentVerificationsRecipientBankAccountHolderVerification
{
    /// <summary>The actual account name returned by the recipient's bank, populated only in the case of a partial match.</summary>
    [JsonProperty("actual_account_name")]
    public string? ActualAccountName { get; set; }

    /// <summary>Result of the verification, could be one of</summary>
    /// <seealso cref="OutboundPaymentVerificationsRecipientBankAccountHolderVerificationResult"/>
    [JsonProperty("result")]
    public string? Result { get; set; }

    /// <summary>Type of the verification that has been performed eg. Confirmation of Payee</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
