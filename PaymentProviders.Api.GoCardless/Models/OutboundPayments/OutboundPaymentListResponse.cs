using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of outbound payments.</summary>
public class OutboundPaymentListResponse
{
    /// <summary>The list of outbound payments from the response.</summary>
    [JsonProperty("outbound_payments")]
    public List<OutboundPayment>? OutboundPayments { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
