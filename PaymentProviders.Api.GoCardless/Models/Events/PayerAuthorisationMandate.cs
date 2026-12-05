using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a payer authorisation mandate resource.</summary>
public class PayerAuthorisationMandate
{
    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }

    /// <summary>For ACH customers only. Required for ACH customers. A string containing the IP address of the payer to whom the mandate belongs (i.e. as a result of their completion of a mandate setup flow in their browser).</summary>
    [JsonProperty("payer_ip_address")]
    public string? PayerIpAddress { get; set; }

    /// <summary>Unique reference. Different schemes have different length and character set requirements. GoCardless will generate a unique reference satisfying the different scheme requirements if this field is left blank.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>A bank payment scheme. Currently "ach", "autogiro", "bacs", "becs", "becs_nz", "betalingsservice", "faster_payments", "pad", "pay_to" and "sepa_core" are supported.</summary>
    /// <seealso cref="PayerAuthorisationMandateScheme"/>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }
}
