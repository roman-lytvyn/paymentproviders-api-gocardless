using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a mandate import link resource.</summary>
public class MandateImportLinks
{
    /// <summary>ID of the associated creditor.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }
}
