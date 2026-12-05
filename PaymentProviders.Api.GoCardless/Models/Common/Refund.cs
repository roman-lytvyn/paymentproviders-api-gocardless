using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a refund resource.</summary>
public class Refund
{
    /// <summary>Amount in minor unit (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>ISO 4217 currency code. This is set to the currency of the refund's payment.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Represents a refund fx resource.</summary>
    [JsonProperty("fx")]
    public RefundFx? Fx { get; set; }

    /// <summary>Unique identifier, beginning with "RF".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Resources linked to this Refund.</summary>
    [JsonProperty("links")]
    public RefundLinks? Links { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }

    /// <summary>An optional reference that will appear on your customer's bank statement. The character limit for this reference is dependent on the scheme. ACH 10 characters Autogiro 11 characters Bacs 10 characters BECS 30 characters BECS NZ 12 characters Betalingsservice 30 characters Faster Payments 18 characters PAD scheme doesn't offer references PayTo 18 characters SEPA 140 characters Note that this reference must be unique (for each merchant) for the BECS scheme as it is a scheme requirement. Restricted: You can only specify a payment reference for Bacs payments (that is, when collecting from the UK) if you're on the GoCardless Plus, Pro or Enterprise packages. Restricted: You can not specify a payment reference for Faster Payments.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>One of:</summary>
    /// <seealso cref="RefundStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
