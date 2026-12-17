using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of mandates.</summary>
public class MandateListResponse
{
    /// <summary>The list of mandates from the response.</summary>
    [JsonProperty("mandates")]
    public List<Mandate>? Mandates { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
