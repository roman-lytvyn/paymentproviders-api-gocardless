using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a event source resource.</summary>
public class EventSource
{
    /// <summary>The name of the event's source.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The type of the event's source.</summary>
    /// <seealso cref="EventSourceType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
