using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single outbound payment.</summary>
public class OutboundPaymentResponse
{
    /// <summary>The outbound payment from the response.</summary>
    [JsonProperty("outbound_payments")]
    public OutboundPayment? OutboundPayments { get; set; }
}
