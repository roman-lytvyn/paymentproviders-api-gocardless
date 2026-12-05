using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single outbound payment import.</summary>
public class OutboundPaymentImportResponse
{
    /// <summary>The outbound payment import from the response.</summary>
    [JsonProperty("outbound_payment_imports")]
    public OutboundPaymentImport? OutboundPaymentImports { get; set; }
}
