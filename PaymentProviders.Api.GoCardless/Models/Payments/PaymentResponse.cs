using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single payment.</summary>
public class PaymentResponse
{
    /// <summary>The payment from the response.</summary>
    [JsonProperty("payments")]
    public Payment? Payments { get; set; }
}
