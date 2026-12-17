using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single instalment schedule.</summary>
public class InstalmentScheduleResponse
{
    /// <summary>The instalment schedule from the response.</summary>
    [JsonProperty("instalment_schedules")]
    public InstalmentSchedule? InstalmentSchedules { get; set; }
}
