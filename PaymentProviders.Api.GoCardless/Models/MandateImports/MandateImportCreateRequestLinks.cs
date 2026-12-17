using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class MandateImportCreateRequestLinks
{
    /// <summary>ID of the associated creditor. Only required if your account manages multiple creditors.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }
}
