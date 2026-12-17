using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single funds availability.</summary>
public class FundsAvailabilityResponse
{
    /// <summary>The funds availability from the response.</summary>
    [JsonProperty("funds_availabilities")]
    public FundsAvailability? FundsAvailabilities { get; set; }
}
