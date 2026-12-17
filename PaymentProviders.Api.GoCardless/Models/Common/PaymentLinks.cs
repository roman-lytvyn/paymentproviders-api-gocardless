using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this Payment</summary>
public class PaymentLinks
{
    /// <summary>ID of creditor to which the collected payment will be sent.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }

    /// <summary>ID of instalment_schedule from which this payment was created. Note: this property will only be present if this payment is part of an instalment schedule.</summary>
    [JsonProperty("instalment_schedule")]
    public string? InstalmentSchedule { get; set; }

    /// <summary>ID of the mandate against which this payment should be collected.</summary>
    [JsonProperty("mandate")]
    public string? Mandate { get; set; }

    /// <summary>ID of payout which contains the funds from this payment. Note: this property will not be present until the payment has been successfully collected.</summary>
    [JsonProperty("payout")]
    public string? Payout { get; set; }

    /// <summary>ID of subscription from which this payment was created. Note: this property will only be present if this payment is part of a subscription.</summary>
    [JsonProperty("subscription")]
    public string? Subscription { get; set; }
}
