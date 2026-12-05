using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single export.</summary>
public class ExportResponse
{
    /// <summary>The export from the response.</summary>
    [JsonProperty("exports")]
    public Export? Exports { get; set; }
}
