using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of instalment schedules.</summary>
public class InstalmentScheduleListResponse
{
    /// <summary>The list of instalment schedules from the response.</summary>
    [JsonProperty("instalment_schedules")]
    public List<InstalmentSchedule>? InstalmentSchedules { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
