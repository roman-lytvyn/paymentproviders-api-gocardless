using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a payer theme resource.</summary>
public class PayerTheme
{
    /// <summary>Unique identifier, beginning with "PTH".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}
