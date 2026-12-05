using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class MandateImportEntryCreateRequestLinks
{
    /// <summary>Unique identifier, beginning with "IM".</summary>
    [JsonProperty("mandate_import")]
    public string? MandateImport { get; set; }
}
