using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single payer theme.</summary>
public class PayerThemeResponse
{
    /// <summary>The payer theme from the response.</summary>
    [JsonProperty("payer_themes")]
    public PayerTheme? PayerThemes { get; set; }
}
