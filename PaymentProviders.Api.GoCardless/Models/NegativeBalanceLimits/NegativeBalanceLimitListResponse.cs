using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of negative balance limits.</summary>
public class NegativeBalanceLimitListResponse
{
    /// <summary>The list of negative balance limits from the response.</summary>
    [JsonProperty("negative_balance_limits")]
    public List<NegativeBalanceLimit>? NegativeBalanceLimits { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
