using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a scenario simulator resource.</summary>
public class ScenarioSimulator
{
    /// <summary>The unique identifier of the simulator, used to initiate simulations. One of:</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}
