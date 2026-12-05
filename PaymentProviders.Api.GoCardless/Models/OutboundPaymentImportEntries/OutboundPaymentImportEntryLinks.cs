using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this OutboundPaymentImportEntry</summary>
public class OutboundPaymentImportEntryLinks
{
    /// <summary>ID of the associated outbound payment, once the entry has been processed.</summary>
    [JsonProperty("outbound_payment")]
    public string? OutboundPayment { get; set; }

    /// <summary>ID of the associated import.</summary>
    [JsonProperty("outbound_payment_import")]
    public string? OutboundPaymentImport { get; set; }

    /// <summary>ID of the recipient bank account.</summary>
    [JsonProperty("recipient_bank_account")]
    public string? RecipientBankAccount { get; set; }
}
