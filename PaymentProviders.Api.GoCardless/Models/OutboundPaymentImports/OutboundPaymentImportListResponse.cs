using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of outbound payment imports.</summary>
public class OutboundPaymentImportListResponse
{
    /// <summary>The list of outbound payment imports from the response.</summary>
    [JsonProperty("outbound_payment_imports")]
    public List<OutboundPaymentImport>? OutboundPaymentImports { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
