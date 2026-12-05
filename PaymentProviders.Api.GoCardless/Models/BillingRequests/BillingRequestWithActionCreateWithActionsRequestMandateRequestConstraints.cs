using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Constraints that will apply to the mandate_request. (Optional) Specifically required for PayTo and VRP.</summary>
public class BillingRequestWithActionCreateWithActionsRequestMandateRequestConstraints
{
    /// <summary>The latest date at which payments can be taken, must occur after start_date if present</summary>
    [JsonProperty("end_date")]
    public string? EndDate { get; set; }

    /// <summary>The maximum amount that can be charged for a single payment in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR). Note: Required for PayTo and VRP.</summary>
    [JsonProperty("max_amount_per_payment")]
    public long? MaxAmountPerPayment { get; set; }

    /// <summary>A constraint where you can specify info (free text string) about how payments are calculated. For use when payments vary and cannot be expressed as a fixed amount and frequency. Note: This is only supported for ACH and PAD schemes.</summary>
    [JsonProperty("payment_method")]
    public string? PaymentMethod { get; set; }

    /// <summary>Caps on the total amount and/or number of payments that can be collected within a repeating period (e.g. no more than a set amount per month), as opposed to <c>max_amount_per_payment</c> which caps a single payment.</summary>
    [JsonProperty("periodic_limits")]
    public List<BillingRequestWithActionCreateWithActionsRequestMandateRequestConstraintsPeriodicLimitsItem>? PeriodicLimits { get; set; }

    /// <summary>The date from which payments can be taken.</summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }
}
