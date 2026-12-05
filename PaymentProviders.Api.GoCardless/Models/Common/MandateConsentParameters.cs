using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a mandate consent parameter resource.</summary>
public class MandateConsentParameters
{
    /// <summary>The currency for the consent parameters</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The latest date at which payments can be taken, must occur after start_date if present</summary>
    [JsonProperty("end_date")]
    public string? EndDate { get; set; }

    /// <summary>The fixed amount for each payment, in the lowest denomination for the currency</summary>
    [JsonProperty("fixed_amount_per_payment")]
    public long? FixedAmountPerPayment { get; set; }

    /// <summary>Unique identifier for the consent parameters</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The maximum amount that can be charged for a single payment</summary>
    [JsonProperty("max_amount_per_payment")]
    public long? MaxAmountPerPayment { get; set; }

    /// <summary>The maximum total amount that can be charged for all payments in this period</summary>
    [JsonProperty("max_amount_per_period")]
    public long? MaxAmountPerPeriod { get; set; }

    /// <summary>The maximum number of payments that can be collected in this period</summary>
    [JsonProperty("max_payments_per_period")]
    public long? MaxPaymentsPerPeriod { get; set; }

    /// <summary>The repeating period for this mandate</summary>
    /// <seealso cref="MandateConsentParametersPeriod"/>
    [JsonProperty("period")]
    public string? Period { get; set; }

    /// <summary>The alignment of the payment period.</summary>
    /// <seealso cref="MandateConsentParametersPeriodAlignment"/>
    [JsonProperty("period_alignment")]
    public string? PeriodAlignment { get; set; }

    /// <summary>The scheme associated with the consent parameters</summary>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }

    /// <summary>The date from which payments can be taken</summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }
}
