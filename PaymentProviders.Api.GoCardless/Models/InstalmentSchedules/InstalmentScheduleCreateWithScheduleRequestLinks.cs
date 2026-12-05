using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class InstalmentScheduleCreateWithScheduleRequestLinks
{
    /// <summary>ID of the associated mandate which the instalment schedule will create payments against.</summary>
    [JsonProperty("mandate")]
    public string? Mandate { get; set; }
}
