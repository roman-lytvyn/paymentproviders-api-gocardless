using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a outbound payment resource.</summary>
public class OutboundPayment
{
    /// <summary>Amount, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Fixed timestamp, recording when the outbound payment was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>ISO 4217 currency. Currently only "GBP" is supported.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>A human-readable description of the outbound payment</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>A future date on which the outbound payment should be sent. If not specified, the payment will be sent as soon as possible.</summary>
    [JsonProperty("execution_date")]
    public string? ExecutionDate { get; set; }

    /// <summary>Unique identifier of the outbound payment.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Indicates whether the outbound payment is a withdrawal to your verified business bank account.</summary>
    [JsonProperty("is_withdrawal")]
    public bool? IsWithdrawal { get; set; }

    /// <summary>Resources linked to this OutboundPayment.</summary>
    [JsonProperty("links")]
    public OutboundPaymentLinks? Links { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }

    /// <summary>An optional reference that will appear on your customer's bank statement. The character limit for this reference is dependent on the scheme. Faster Payments 18 characters, including: "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 &amp;amp;-./"</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>Bank payment scheme to process the outbound payment. Currently only "faster_payments" (GBP) is supported.</summary>
    /// <seealso cref="OutboundPaymentScheme"/>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }

    /// <summary>One of:</summary>
    /// <seealso cref="OutboundPaymentStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Contains details of the verifications performed for the outbound payment</summary>
    [JsonProperty("verifications")]
    public OutboundPaymentVerifications? Verifications { get; set; }
}
