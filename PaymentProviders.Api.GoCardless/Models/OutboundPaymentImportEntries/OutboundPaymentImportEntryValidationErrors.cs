using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a outbound payment import entry validation error resource.</summary>
public class OutboundPaymentImportEntryValidationErrors
{
    /// <summary>Validation errors for the outbound payment fields.</summary>
    [JsonProperty("outbound_payment")]
    public OutboundPaymentImportEntryValidationErrorsOutboundPayment? OutboundPayment { get; set; }
}
