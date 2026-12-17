using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a logo resource.</summary>
public class Logo
{
    /// <summary>Unique identifier, beginning with "LO".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}
