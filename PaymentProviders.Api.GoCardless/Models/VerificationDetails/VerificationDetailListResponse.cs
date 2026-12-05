using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of verification details.</summary>
public class VerificationDetailListResponse
{
    /// <summary>The list of verification details from the response.</summary>
    [JsonProperty("verification_details")]
    public List<VerificationDetail>? VerificationDetails { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
