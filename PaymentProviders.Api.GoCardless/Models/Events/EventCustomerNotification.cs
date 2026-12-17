using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a event customer notification resource.</summary>
public class EventCustomerNotification
{
    /// <summary>Time after which GoCardless will send the notification by email.</summary>
    [JsonProperty("deadline")]
    public string? Deadline { get; set; }

    /// <summary>The id of the notification.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether or not the notification must be sent.</summary>
    [JsonProperty("mandatory")]
    public bool? Mandatory { get; set; }

    /// <summary>See here for a complete list of customer notification types.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
