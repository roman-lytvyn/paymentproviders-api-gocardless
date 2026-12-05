using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Creates a new payer theme associated with a creditor. If a creditor already has payer themes, this will update the existing payer theme linked to the creditor.</summary>
public class PayerThemeCreateForCreditorRequest
{
    /// <summary>Colour for buttons background (hexcode)</summary>
    [JsonProperty("button_background_colour")]
    public string? ButtonBackgroundColour { get; set; }

    /// <summary>Colour for content box border (hexcode)</summary>
    [JsonProperty("content_box_border_colour")]
    public string? ContentBoxBorderColour { get; set; }

    /// <summary>Colour for header background (hexcode)</summary>
    [JsonProperty("header_background_colour")]
    public string? HeaderBackgroundColour { get; set; }

    /// <summary>Colour for text links (hexcode)</summary>
    [JsonProperty("link_text_colour")]
    public string? LinkTextColour { get; set; }

    /// <summary>Linked resources.</summary>
    [JsonProperty("links")]
    public PayerThemeCreateForCreditorRequestLinks? Links { get; set; }
}
