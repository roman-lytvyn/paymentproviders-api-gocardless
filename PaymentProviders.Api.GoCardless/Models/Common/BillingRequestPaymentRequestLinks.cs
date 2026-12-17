using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this BillingRequestPaymentRequest</summary>
public class BillingRequestPaymentRequestLinks
{
    /// <summary>(Optional) ID of the payment that was created from this payment request.</summary>
    [JsonProperty("payment")]
    public string? Payment { get; set; }
}
