using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Cancels an outbound payment. Only outbound payments with either <c>verifying</c>, <c>pending_approval</c>, or <c>scheduled</c> status can be cancelled. Once an outbound payment is <c>executing</c>, the money moving process has begun and cannot be reversed.</summary>
public class OutboundPaymentCancelRequest
{
    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }
}
