using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class SchemeIdentifierCreateRequestLinks
{
    /// <summary>required ID of the associated creditor.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }
}
