using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of payouts.</summary>
public class PayoutListResponse
{
    /// <summary>The list of payouts from the response.</summary>
    [JsonProperty("payouts")]
    public List<Payout>? Payouts { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
