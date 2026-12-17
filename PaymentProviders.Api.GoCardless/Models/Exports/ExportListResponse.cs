using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of exports.</summary>
public class ExportListResponse
{
    /// <summary>The list of exports from the response.</summary>
    [JsonProperty("exports")]
    public List<Export>? Exports { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
