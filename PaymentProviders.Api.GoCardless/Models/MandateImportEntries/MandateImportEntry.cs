using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a mandate import entry resource.</summary>
public class MandateImportEntry
{
    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Resources linked to this MandateImportEntry.</summary>
    [JsonProperty("links")]
    public MandateImportEntryLinks? Links { get; set; }

    /// <summary>Per-resource processing errors</summary>
    [JsonProperty("processing_errors")]
    public Dictionary<string, string>? ProcessingErrors { get; set; }

    /// <summary>A unique identifier for this entry, which you can use (once the import has been processed by GoCardless) to identify the records that have been created. Limited to 255 characters.</summary>
    [JsonProperty("record_identifier")]
    public string? RecordIdentifier { get; set; }
}
