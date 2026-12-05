using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a payer authorisation incomplete field resource.</summary>
public class PayerAuthorisationIncompleteField
{
    /// <summary>The root resource.</summary>
    [JsonProperty("field")]
    public string? Field { get; set; }

    /// <summary>A localised error message</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }

    /// <summary>The path to the field e.g. "/payer_authorisations/customer/city"</summary>
    [JsonProperty("request_pointer")]
    public string? RequestPointer { get; set; }
}
