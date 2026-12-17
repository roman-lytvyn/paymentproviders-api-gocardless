using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of blocks.</summary>
public class BlockListResponse
{
    /// <summary>The list of blocks from the response.</summary>
    [JsonProperty("blocks")]
    public List<Block>? Blocks { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
