using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of events.</summary>
public class EventListResponse
{
    /// <summary>The list of events from the response.</summary>
    [JsonProperty("events")]
    public List<GoCardlessEvent>? Events { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }

    /// <summary>Linked resources.</summary>
    [JsonProperty("linked")]
    public Linked? Linked { get; set; }
}
