using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a funds availability resource.</summary>
public class FundsAvailability
{
    /// <summary>Indicates if the amount is available</summary>
    [JsonProperty("available")]
    public bool? Available { get; set; }
}
