using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class OutboundPaymentCreateRequestLinks
{
    /// <summary>ID of the creditor who sends the outbound payment.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }

    /// <summary>ID of the outbound payment import that created this outbound payment.</summary>
    [JsonProperty("outbound_payment_import")]
    public string? OutboundPaymentImport { get; set; }

    /// <summary>ID of the customer bank account which receives the outbound payment.</summary>
    [JsonProperty("recipient_bank_account")]
    public string? RecipientBankAccount { get; set; }
}
