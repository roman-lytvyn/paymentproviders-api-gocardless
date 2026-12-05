using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a export resource.</summary>
public class Export
{
    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The currency of the export (if applicable)</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Download url for the export file. Subject to expiry.</summary>
    [JsonProperty("download_url")]
    public string? DownloadUrl { get; set; }

    /// <summary>Error message if the export encountered an error during processing.</summary>
    [JsonProperty("error_message")]
    public string? ErrorMessage { get; set; }

    /// <summary>The type of the export</summary>
    /// <seealso cref="ExportExportType"/>
    [JsonProperty("export_type")]
    public string? ExportType { get; set; }

    /// <summary>Unique identifier, beginning with "EX".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}
