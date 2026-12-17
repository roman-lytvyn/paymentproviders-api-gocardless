using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a instalment schedule link resource.</summary>
public class InstalmentScheduleLinks
{
    /// <summary>ID of the associated customer.</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }

    /// <summary>ID of the associated mandate which the instalment schedule will create payments against.</summary>
    [JsonProperty("mandate")]
    public string? Mandate { get; set; }

    /// <summary>Array of IDs of the associated payments</summary>
    [JsonProperty("payments")]
    public List<string>? Payments { get; set; }
}
