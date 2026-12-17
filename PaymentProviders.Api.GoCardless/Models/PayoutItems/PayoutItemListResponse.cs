using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of payout items.</summary>
public class PayoutItemListResponse
{
    /// <summary>The list of payout items from the response.</summary>
    [JsonProperty("payout_items")]
    public List<PayoutItem>? PayoutItems { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
