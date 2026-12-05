using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of refunds.</summary>
public class RefundListResponse
{
    /// <summary>The list of refunds from the response.</summary>
    [JsonProperty("refunds")]
    public List<Refund>? Refunds { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
