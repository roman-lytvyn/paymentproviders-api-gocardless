using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class ScenarioSimulatorRunRequestLinks
{
    /// <summary>ID of the resource to run the simulation against. Must be same type of resource as the simulator that is being run. eg. Payment ID for <c>payment_failed</c>, Mandate ID for <c>mandate_activated</c> etc</summary>
    [JsonProperty("resource")]
    public string? Resource { get; set; }
}
