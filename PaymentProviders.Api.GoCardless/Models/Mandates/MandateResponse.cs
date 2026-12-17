using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single mandate.</summary>
public class MandateResponse
{
    /// <summary>The mandate from the response.</summary>
    [JsonProperty("mandates")]
    public Mandate? Mandates { get; set; }
}
