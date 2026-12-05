using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request with action billing requests instalment schedule request instalments with date resource.</summary>
public class BillingRequestWithActionBillingRequestsInstalmentScheduleRequestInstalmentsWithDate
{
    /// <summary>Amount, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>A future date on which the payment should be collected. If the date is before the next_possible_charge_date on the mandate, it will be automatically rolled forwards to that date.</summary>
    [JsonProperty("charge_date")]
    public string? ChargeDate { get; set; }

    /// <summary>A human-readable description of the payment. This will be included in the notification email GoCardless sends to your customer if your organisation does not send its own notifications (see compliance requirements).</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }
}
