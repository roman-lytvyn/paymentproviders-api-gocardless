using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this Subscription</summary>
public class SubscriptionLinks
{
    /// <summary>ID of the associated mandate which the subscription will create payments against.</summary>
    [JsonProperty("mandate")]
    public string? Mandate { get; set; }
}
