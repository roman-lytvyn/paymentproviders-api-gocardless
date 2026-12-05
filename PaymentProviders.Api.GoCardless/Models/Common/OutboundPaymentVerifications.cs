using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a outbound payment verification resource.</summary>
public class OutboundPaymentVerifications
{
    /// <summary>Checks if the recipient owns the provided bank account</summary>
    [JsonProperty("recipient_bank_account_holder_verification")]
    public OutboundPaymentVerificationsRecipientBankAccountHolderVerification? RecipientBankAccountHolderVerification { get; set; }
}
