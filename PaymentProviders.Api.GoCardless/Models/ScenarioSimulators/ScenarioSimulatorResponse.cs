using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single scenario simulator.</summary>
public class ScenarioSimulatorResponse
{
    /// <summary>The scenario simulator from the response.</summary>
    [JsonProperty("scenario_simulators")]
    public ScenarioSimulator? ScenarioSimulators { get; set; }
}
