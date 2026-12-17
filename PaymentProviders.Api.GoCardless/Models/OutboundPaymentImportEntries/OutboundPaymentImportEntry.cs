using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a outbound payment import entry resource.</summary>
public class OutboundPaymentImportEntry
{
    /// <summary>Amount, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Unique identifier, beginning with "IE".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Resources linked to this OutboundPaymentImportEntry.</summary>
    [JsonProperty("links")]
    public OutboundPaymentImportEntryLinks? Links { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Fixed timestamp, recording when this entry was processed.</summary>
    [JsonProperty("processed_at")]
    public string? ProcessedAt { get; set; }

    /// <summary>An optional reference for the outbound payment.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>Bank payment scheme to process the outbound payment. Currently only "faster_payments" (GBP) is supported.</summary>
    /// <seealso cref="OutboundPaymentImportEntryScheme"/>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }

    /// <summary>Per-field validation errors for this entry, keyed by resource type and then by field name.</summary>
    [JsonProperty("validation_errors")]
    public OutboundPaymentImportEntryValidationErrors? ValidationErrors { get; set; }

    /// <summary>The result of bank account holder verification, if performed.</summary>
    /// <seealso cref="OutboundPaymentImportEntryVerificationResult"/>
    [JsonProperty("verification_result")]
    public string? VerificationResult { get; set; }
}
