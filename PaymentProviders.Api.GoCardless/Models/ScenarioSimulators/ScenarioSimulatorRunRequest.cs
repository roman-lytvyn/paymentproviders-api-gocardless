using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Runs the specific scenario simulator against the specific resource</summary>
public class ScenarioSimulatorRunRequest
{
    /// <summary>Linked resources.</summary>
    [JsonProperty("links")]
    public ScenarioSimulatorRunRequestLinks? Links { get; set; }
}
