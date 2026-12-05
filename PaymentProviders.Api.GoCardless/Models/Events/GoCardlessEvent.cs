using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a event resource.</summary>
public class GoCardlessEvent
{
    /// <summary>What has happened to the resource. See Event Types for the possible actions.</summary>
    [JsonProperty("action")]
    public string? Action { get; set; }

    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Present only in webhooks when an integrator is authorised to send their own notifications. See here for further information.</summary>
    [JsonProperty("customer_notifications")]
    public List<EventCustomerNotification>? CustomerNotifications { get; set; }

    /// <summary>Represents a event detail resource.</summary>
    [JsonProperty("details")]
    public EventDetails? Details { get; set; }

    /// <summary>Unique identifier, beginning with "EV".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Resources linked to this Event.</summary>
    [JsonProperty("links")]
    public EventLinks? Links { get; set; }

    /// <summary>The metadata that was passed when making the API request that triggered the event (for instance, cancelling a mandate).</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }

    /// <summary>The metadata of the resource that the event is for. For example, this field will have the same value of the <c>mandate[metadata]</c> field on the response you would receive from performing a GET request on a mandate.</summary>
    [JsonProperty("resource_metadata")]
    public Dictionary<string, object>? ResourceMetadata { get; set; }

    /// <summary>The resource type for this event.</summary>
    /// <seealso cref="GoCardlessEventResourceType"/>
    [JsonProperty("resource_type")]
    public string? ResourceType { get; set; }

    /// <summary>Audit information about the source of the event.</summary>
    [JsonProperty("source")]
    public EventSource? Source { get; set; }
}
