using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single mandate import entry.</summary>
public class MandateImportEntryResponse
{
    /// <summary>The mandate import entry from the response.</summary>
    [JsonProperty("mandate_import_entries")]
    public MandateImportEntry? MandateImportEntries { get; set; }
}
