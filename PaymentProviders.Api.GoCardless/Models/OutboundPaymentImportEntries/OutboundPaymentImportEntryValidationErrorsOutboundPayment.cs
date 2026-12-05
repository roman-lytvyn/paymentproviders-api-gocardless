using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a outbound payment import entry validation errors outbound payment resource.</summary>
public class OutboundPaymentImportEntryValidationErrorsOutboundPayment
{
    /// <summary>Errors related to the amount field.</summary>
    [JsonProperty("amount")]
    public List<string>? Amount { get; set; }

    /// <summary>Errors related to the recipient bank account.</summary>
    [JsonProperty("recipient_bank_account")]
    public List<string>? RecipientBankAccount { get; set; }

    /// <summary>Errors related to the reference field.</summary>
    [JsonProperty("reference")]
    public List<string>? Reference { get; set; }

    /// <summary>Bank payment scheme to process the outbound payment. Currently only "faster_payments" (GBP) is supported.</summary>
    /// <seealso cref="OutboundPaymentImportEntryValidationErrorsOutboundPaymentScheme"/>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }
}
