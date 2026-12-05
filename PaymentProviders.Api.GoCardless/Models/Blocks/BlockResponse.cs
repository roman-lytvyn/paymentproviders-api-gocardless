using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single block.</summary>
public class BlockResponse
{
    /// <summary>The block from the response.</summary>
    [JsonProperty("blocks")]
    public Block? Blocks { get; set; }
}
