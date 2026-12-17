using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single payout.</summary>
public class PayoutResponse
{
    /// <summary>The payout from the response.</summary>
    [JsonProperty("payouts")]
    public Payout? Payouts { get; set; }
}
