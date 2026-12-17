using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class LogoCreateForCreditorRequestLinks
{
    /// <summary>ID of the creditor the logo belongs to</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }
}
