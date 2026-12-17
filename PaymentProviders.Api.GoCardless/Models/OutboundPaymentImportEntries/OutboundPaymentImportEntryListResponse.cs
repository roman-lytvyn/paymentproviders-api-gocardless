using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of outbound payment import entries.</summary>
public class OutboundPaymentImportEntryListResponse
{
    /// <summary>The list of outbound payment import entries from the response.</summary>
    [JsonProperty("outbound_payment_import_entries")]
    public List<OutboundPaymentImportEntry>? OutboundPaymentImportEntries { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
