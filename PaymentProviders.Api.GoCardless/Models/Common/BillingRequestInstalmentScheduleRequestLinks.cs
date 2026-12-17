using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this BillingRequestInstalmentScheduleRequest</summary>
public class BillingRequestInstalmentScheduleRequestLinks
{
    /// <summary>(Optional) ID of the instalment_schedule that was created from this instalment schedule request.</summary>
    [JsonProperty("instalment_schedule")]
    public string? InstalmentSchedule { get; set; }
}
