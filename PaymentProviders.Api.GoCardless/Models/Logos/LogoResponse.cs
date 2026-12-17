using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single logo.</summary>
public class LogoResponse
{
    /// <summary>The logo from the response.</summary>
    [JsonProperty("logos")]
    public Logo? Logos { get; set; }
}
