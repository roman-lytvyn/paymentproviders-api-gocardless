using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a customer notification resource.</summary>
public class CustomerNotification
{
    /// <summary>The action that was taken on the notification. Currently this can only be <c>handled</c>, which means the integrator sent the notification themselves.</summary>
    [JsonProperty("action_taken")]
    public string? ActionTaken { get; set; }

    /// <summary>Fixed timestamp, recording when this action was taken.</summary>
    [JsonProperty("action_taken_at")]
    public string? ActionTakenAt { get; set; }

    /// <summary>A string identifying the integrator who was able to handle this notification.</summary>
    [JsonProperty("action_taken_by")]
    public string? ActionTakenBy { get; set; }

    /// <summary>The id of the notification.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Resources linked to this CustomerNotification.</summary>
    [JsonProperty("links")]
    public CustomerNotificationLinks? Links { get; set; }

    /// <summary>The type of notification the customer shall receive.</summary>
    /// <seealso cref="CustomerNotificationType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
