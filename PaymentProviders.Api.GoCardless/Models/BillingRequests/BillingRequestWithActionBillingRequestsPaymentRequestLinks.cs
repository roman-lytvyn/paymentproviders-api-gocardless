using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this BillingRequestWithActionBillingRequestsPaymentRequest</summary>
public class BillingRequestWithActionBillingRequestsPaymentRequestLinks
{
    /// <summary>(Optional) ID of the payment that was created from this payment request.</summary>
    [JsonProperty("payment")]
    public string? Payment { get; set; }
}
