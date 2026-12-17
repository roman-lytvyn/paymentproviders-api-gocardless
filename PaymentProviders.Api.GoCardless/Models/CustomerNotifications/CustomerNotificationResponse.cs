using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single customer notification.</summary>
public class CustomerNotificationResponse
{
    /// <summary>The customer notification from the response.</summary>
    [JsonProperty("customer_notifications")]
    public CustomerNotification? CustomerNotifications { get; set; }
}
