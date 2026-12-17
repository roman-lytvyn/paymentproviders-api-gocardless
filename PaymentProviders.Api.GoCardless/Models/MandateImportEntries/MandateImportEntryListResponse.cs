using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of mandate import entries.</summary>
public class MandateImportEntryListResponse
{
    /// <summary>The list of mandate import entries from the response.</summary>
    [JsonProperty("mandate_import_entries")]
    public List<MandateImportEntry>? MandateImportEntries { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
