using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Creates an outbound payment to your verified business bank account as the recipient.</summary>
public class OutboundPaymentWithdrawRequest
{
    /// <summary>Amount, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>A human-readable description of the outbound payment</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>A future date on which the outbound payment should be sent. If not specified, the payment will be sent as soon as possible.</summary>
    [JsonProperty("execution_date")]
    public string? ExecutionDate { get; set; }

    /// <summary>Linked resources.</summary>
    [JsonProperty("links")]
    public OutboundPaymentWithdrawRequestLinks? Links { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>An optional reference that will appear on your customer's bank statement. The character limit for this reference is dependent on the scheme. Faster Payments 18 characters, including: "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 &amp;amp;-./"</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>Bank payment scheme to process the outbound payment. Currently only "faster_payments" (GBP) is supported.</summary>
    /// <seealso cref="OutboundPaymentWithdrawRequestScheme"/>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }
}
