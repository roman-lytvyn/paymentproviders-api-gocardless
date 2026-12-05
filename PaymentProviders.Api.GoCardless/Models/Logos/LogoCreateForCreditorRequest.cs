using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Creates a new logo associated with a creditor. If a creditor already has a logo, this will update the existing logo linked to the creditor.</summary>
public class LogoCreateForCreditorRequest
{
    /// <summary>Base64 encoded string.</summary>
    [JsonProperty("image")]
    public string? Image { get; set; }

    /// <summary>Linked resources.</summary>
    [JsonProperty("links")]
    public LogoCreateForCreditorRequestLinks? Links { get; set; }
}
