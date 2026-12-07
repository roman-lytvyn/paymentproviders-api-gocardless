using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request with action billing requests instalment schedule request resource.</summary>
public class BillingRequestWithActionBillingRequestsInstalmentScheduleRequest
{
    /// <summary>The amount to be deducted from each payment as an app fee, to be paid to the partner integration which created the subscription, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("app_fee")]
    public long? AppFee { get; set; }

    /// <summary>ISO 4217 currency code. Currently "USD" and "CAD" are supported.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>An explicit array of instalment payments, each specifying at least an <c>amount</c> and <c>charge_date</c>. See create (with dates)</summary>
    [JsonProperty("instalments_with_dates")]
    public List<BillingRequestWithActionBillingRequestsInstalmentScheduleRequestInstalmentsWithDate>? InstalmentsWithDates { get; set; }

    /// <summary>Frequency of the payments you want to create, together with an array of payment amounts to be collected, with a specified start date for the first payment. See create (with schedule)</summary>
    [JsonProperty("instalments_with_schedule")]
    public BillingRequestWithActionBillingRequestsInstalmentScheduleRequestInstalmentsWithSchedule? InstalmentsWithSchedule { get; set; }

    /// <summary>Resources linked to this BillingRequestWithActionBillingRequestsInstalmentScheduleRequest.</summary>
    [JsonProperty("links")]
    public BillingRequestWithActionBillingRequestsInstalmentScheduleRequestLinks? Links { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Name of the instalment schedule, up to 100 chars. This name will also be copied to the payments of the instalment schedule if you use schedule-based creation.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>An optional payment reference. This will be set as the reference on each payment created and will appear on your customer's bank statement. See the documentation for the create payment endpoint for more details.</summary>
    [JsonProperty("payment_reference")]
    public string? PaymentReference { get; set; }

    /// <summary>On failure, automatically retry payments using intelligent retries. Default is <c>false</c>. Important: To be able to use intelligent retries, Success+ needs to be enabled in GoCardless dashboard.</summary>
    [JsonProperty("retry_if_possible")]
    public bool? RetryIfPossible { get; set; }

    /// <summary>The total amount of the instalment schedule, defined as the sum of all individual payments, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR). If the requested payment amounts do not sum up correctly, a validation error will be returned.</summary>
    [JsonProperty("total_amount")]
    public long? TotalAmount { get; set; }
}
