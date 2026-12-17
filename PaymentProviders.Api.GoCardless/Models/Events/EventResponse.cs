using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single event.</summary>
public class EventResponse
{
    /// <summary>The event from the response.</summary>
    [JsonProperty("events")]
    public GoCardlessEvent? Events { get; set; }
}
