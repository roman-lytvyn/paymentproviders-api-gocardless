using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Creates a new mandate object.</summary>
public class MandateCreateRequest
{
    /// <summary>This field is ACH specific, sometimes referred to as SEC code.</summary>
    /// <seealso cref="MandateCreateRequestAuthorisationSource"/>
    [JsonProperty("authorisation_source")]
    public string? AuthorisationSource { get; set; }

    /// <summary>Linked resources.</summary>
    [JsonProperty("links")]
    public MandateCreateRequestLinks? Links { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>For ACH customers only. Required for ACH customers. A string containing the IP address of the payer to whom the mandate belongs (i.e. as a result of their completion of a mandate setup flow in their browser).</summary>
    [JsonProperty("payer_ip_address")]
    public string? PayerIpAddress { get; set; }

    /// <summary>Unique reference. Different schemes have different length and character set requirements. GoCardless will generate a unique reference satisfying the different scheme requirements if this field is left blank.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>Bank payment scheme to which this mandate and associated payments are submitted. Can be supplied or automatically detected from the customer's bank account.</summary>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }
}
