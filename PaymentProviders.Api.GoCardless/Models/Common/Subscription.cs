using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a subscription resource.</summary>
public class Subscription
{
    /// <summary>Amount in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>The amount to be deducted from each payment as an app fee, to be paid to the partner integration which created the subscription, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("app_fee")]
    public long? AppFee { get; set; }

    /// <summary>The total number of payments that should be taken by this subscription.</summary>
    [JsonProperty("count")]
    public long? Count { get; set; }

    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>ISO 4217 currency code. Currently "AUD", "CAD", "DKK", "EUR", "GBP", "NZD", "SEK" and "USD" are supported.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>As per RFC 2445. The day of the month to charge customers on. <c>1</c> <c>31</c> or <c>-1</c> to indicate the last day of the month. If the chosen day does not exist in a given month (e.g. <c>31</c> in April), the charge is made on the last day of that month.</summary>
    [JsonProperty("day_of_month")]
    public long? DayOfMonth { get; set; }

    /// <summary>The earliest date that will be used as a <c>charge_date</c> on payments created for this subscription if it is resumed. Only present for <c>paused</c> subscriptions. This value will change over time.</summary>
    [JsonProperty("earliest_charge_date_after_resume")]
    public string? EarliestChargeDateAfterResume { get; set; }

    /// <summary>Date on or after which no further payments should be created. If this field is blank and <c>count</c> is not specified, the subscription will continue forever.</summary>
    [JsonProperty("end_date")]
    public string? EndDate { get; set; }

    /// <summary>Unique identifier, beginning with "SB".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Number of <c>interval_units</c> between customer charge dates. Must be greater than or equal to <c>1</c>. Must result in at least one charge date per year. Defaults to <c>1</c>.</summary>
    [JsonProperty("interval")]
    public long? Interval { get; set; }

    /// <summary>The unit of time between customer charge dates. One of <c>weekly</c>, <c>monthly</c> or <c>yearly</c>.</summary>
    /// <seealso cref="SubscriptionIntervalUnit"/>
    [JsonProperty("interval_unit")]
    public string? IntervalUnit { get; set; }

    /// <summary>Resources linked to this Subscription.</summary>
    [JsonProperty("links")]
    public SubscriptionLinks? Links { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Name of the month on which to charge a customer. Must be lowercase. Only applies when the interval_unit is <c>yearly</c>.</summary>
    /// <seealso cref="SubscriptionMonth"/>
    [JsonProperty("month")]
    public string? Month { get; set; }

    /// <summary>Optional name for the subscription. This will be set as the description on each payment created. Must not exceed 255 characters.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Whether the parent plan of this subscription is paused.</summary>
    [JsonProperty("parent_plan_paused")]
    public bool? ParentPlanPaused { get; set; }

    /// <summary>An optional payment reference. This will be set as the reference on each payment created and will appear on your customer's bank statement. See the documentation for the create payment endpoint for more details.</summary>
    [JsonProperty("payment_reference")]
    public string? PaymentReference { get; set; }

    /// <summary>On failure, automatically retry payments using intelligent retries. Default is <c>false</c>. Important: To be able to use intelligent retries, Success+ needs to be enabled in GoCardless dashboard.</summary>
    [JsonProperty("retry_if_possible")]
    public bool? RetryIfPossible { get; set; }

    /// <summary>The date on which the first payment should be charged. Must be on or after the mandate's <c>next_possible_charge_date</c>. When left blank and <c>month</c> or <c>day_of_month</c> are provided, this will be set to the date of the first payment. If created without <c>month</c> or <c>day_of_month</c> this will be set as the mandate's <c>next_possible_charge_date</c></summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }

    /// <summary>One of:</summary>
    /// <seealso cref="SubscriptionStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Up to 10 upcoming payments with their amounts and charge dates.</summary>
    [JsonProperty("upcoming_payments")]
    public List<SubscriptionUpcomingPayment>? UpcomingPayments { get; set; }
}
