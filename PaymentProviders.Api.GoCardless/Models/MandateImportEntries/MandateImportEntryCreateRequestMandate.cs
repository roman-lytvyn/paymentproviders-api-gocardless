using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

public class MandateImportEntryCreateRequestMandate
{
    /// <summary>This field is ACH specific, sometimes referred to as SEC code.</summary>
    /// <seealso cref="MandateImportEntryCreateRequestMandateAuthorisationSource"/>
    [JsonProperty("authorisation_source")]
    public string? AuthorisationSource { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Unique reference. Different schemes have different length and character set requirements. GoCardless will generate a unique reference satisfying the different scheme requirements if this field is left blank.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
