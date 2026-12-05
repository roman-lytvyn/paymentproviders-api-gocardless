using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this CustomerNotification</summary>
public class CustomerNotificationLinks
{
    /// <summary>The customer who should be contacted with this notification.</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }

    /// <summary>The event that triggered the notification to be scheduled.</summary>
    [JsonProperty("event")]
    public string? Event { get; set; }

    /// <summary>The identifier of the related mandate.</summary>
    [JsonProperty("mandate")]
    public string? Mandate { get; set; }

    /// <summary>The identifier of the related payment.</summary>
    [JsonProperty("payment")]
    public string? Payment { get; set; }

    /// <summary>The identifier of the related refund.</summary>
    [JsonProperty("refund")]
    public string? Refund { get; set; }

    /// <summary>The identifier of the related subscription.</summary>
    [JsonProperty("subscription")]
    public string? Subscription { get; set; }
}
