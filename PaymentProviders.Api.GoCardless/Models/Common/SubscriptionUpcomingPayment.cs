using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a subscription upcoming payment resource.</summary>
public class SubscriptionUpcomingPayment
{
    /// <summary>The amount of this payment, in minor unit (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>The date on which this payment will be charged.</summary>
    [JsonProperty("charge_date")]
    public string? ChargeDate { get; set; }
}
