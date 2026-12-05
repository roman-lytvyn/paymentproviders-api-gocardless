using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The entry items contain attributes required to Create an outbound payment. Please refer to that documentation for more information on the requirements for these fields.</summary>
public class OutboundPaymentImportCreateRequestEntryItemsItem
{
    /// <summary>Amount, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }

    /// <summary>ID of the customer bank account which receives the outbound payment.</summary>
    [JsonProperty("recipient_bank_account_id")]
    public string? RecipientBankAccountId { get; set; }

    /// <summary>An optional reference that will appear on your customer's bank statement. The character limit for this reference is dependent on the scheme. Faster Payments 18 characters, including: "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 &amp;amp;-./"</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>Bank payment scheme to process the outbound payment. Currently only "faster_payments" (GBP) is supported.</summary>
    /// <seealso cref="OutboundPaymentImportCreateRequestEntryItemsItemScheme"/>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }
}
