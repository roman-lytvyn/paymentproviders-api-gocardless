using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single verification detail.</summary>
public class VerificationDetailResponse
{
    /// <summary>The verification detail from the response.</summary>
    [JsonProperty("verification_details")]
    public VerificationDetail? VerificationDetails { get; set; }
}
