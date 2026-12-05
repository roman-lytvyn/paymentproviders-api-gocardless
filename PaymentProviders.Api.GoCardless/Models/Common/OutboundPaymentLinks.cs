using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this OutboundPayment</summary>
public class OutboundPaymentLinks
{
    /// <summary>ID of the creditor who sends the outbound payment.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }

    /// <summary>ID of the customer that receives this outbound payment</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }

    /// <summary>ID of the outbound payment import that created this outbound payment.</summary>
    [JsonProperty("outbound_payment_import")]
    public string? OutboundPaymentImport { get; set; }

    /// <summary>ID of the customer bank account which receives the outbound payment.</summary>
    [JsonProperty("recipient_bank_account")]
    public string? RecipientBankAccount { get; set; }
}
