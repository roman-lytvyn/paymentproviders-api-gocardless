using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single refund.</summary>
public class RefundResponse
{
    /// <summary>The refund from the response.</summary>
    [JsonProperty("refunds")]
    public Refund? Refunds { get; set; }
}
