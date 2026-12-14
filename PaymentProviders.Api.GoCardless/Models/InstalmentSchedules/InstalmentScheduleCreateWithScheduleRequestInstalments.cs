using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Frequency of the payments you want to create, together with an array of payment amounts to be collected, with a specified start date for the first payment. See create (with schedule)</summary>
public class InstalmentScheduleCreateWithScheduleRequestInstalments
{
    /// <summary>List of amounts of each instalment, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("amounts")]
    public List<long>? Amounts { get; set; }

    /// <summary>Number of <c>interval_units</c> between charge dates. Must be greater than or equal to <c>1</c>.</summary>
    [JsonProperty("interval")]
    public long? Interval { get; set; }

    /// <summary>The unit of time between customer charge dates. One of <c>weekly</c>, <c>monthly</c> or <c>yearly</c>.</summary>
    /// <seealso cref="InstalmentScheduleCreateWithScheduleRequestInstalmentsIntervalUnit"/>
    [JsonProperty("interval_unit")]
    public string? IntervalUnit { get; set; }

    /// <summary>The date on which the first payment should be charged. Must be on or after the mandate's <c>next_possible_charge_date</c>. When left blank and <c>month</c> or <c>day_of_month</c> are provided, this will be set to the date of the first payment. If created without <c>month</c> or <c>day_of_month</c> this will be set as the mandate's <c>next_possible_charge_date</c></summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }
}
