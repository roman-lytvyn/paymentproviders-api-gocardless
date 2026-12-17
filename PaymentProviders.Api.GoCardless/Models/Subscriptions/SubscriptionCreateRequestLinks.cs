using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class SubscriptionCreateRequestLinks
{
    /// <summary>ID of the associated mandate which the subscription will create payments against.</summary>
    [JsonProperty("mandate")]
    public string? Mandate { get; set; }
}
