using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a mandate import resource.</summary>
public class MandateImport
{
    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Unique identifier, beginning with "IM".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Resources linked to this MandateImport.</summary>
    [JsonProperty("links")]
    public MandateImportLinks? Links { get; set; }

    /// <summary>The scheme of the mandates to be imported. All mandates in a single mandate import must be for the same scheme.</summary>
    /// <seealso cref="MandateImportScheme"/>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }

    /// <summary>The status of the mandate import.</summary>
    /// <seealso cref="MandateImportStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
