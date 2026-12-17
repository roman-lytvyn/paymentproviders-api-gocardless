using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class PaymentCreateRequestLinks
{
    /// <summary>ID of the mandate against which this payment should be collected.</summary>
    [JsonProperty("mandate")]
    public string? Mandate { get; set; }
}
