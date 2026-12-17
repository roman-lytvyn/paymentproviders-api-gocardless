using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request with action billing requests mandate request constraint periodic limit resource.</summary>
public class BillingRequestWithActionBillingRequestsMandateRequestConstraintPeriodicLimit
{
    /// <summary>The alignment of the period. Defaults to <c>creation_date</c> if not specified.</summary>
    /// <seealso cref="BillingRequestWithActionBillingRequestsMandateRequestConstraintPeriodicLimitAlignment"/>
    [JsonProperty("alignment")]
    public string? Alignment { get; set; }

    /// <summary>The maximum number of payments that can be collected in this periodic limit.</summary>
    [JsonProperty("max_payments")]
    public long? MaxPayments { get; set; }

    /// <summary>The maximum total amount that can be charged for all payments in this periodic limit, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("max_total_amount")]
    public long? MaxTotalAmount { get; set; }

    /// <summary>The repeating period for this mandate. Required whenever a periodic limit is provided (for both VRP and PayTo). If periodic_limits is omitted entirely for PayTo, this defaults to flexible.</summary>
    /// <seealso cref="BillingRequestWithActionBillingRequestsMandateRequestConstraintPeriodicLimitPeriod"/>
    [JsonProperty("period")]
    public string? Period { get; set; }
}
