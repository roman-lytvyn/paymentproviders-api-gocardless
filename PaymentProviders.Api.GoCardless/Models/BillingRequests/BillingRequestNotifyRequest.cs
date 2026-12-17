using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Notifies the customer linked to the billing request, asking them to authorise it. Currently, the customer can only be notified by email.</summary>
public class BillingRequestNotifyRequest
{
    /// <summary>Currently, can only be <c>email</c>.</summary>
    [JsonProperty("notification_type")]
    public string? NotificationType { get; set; }

    /// <summary>URL that the payer can be redirected to after authorising the payment.</summary>
    [JsonProperty("redirect_uri")]
    public string? RedirectUri { get; set; }
}
