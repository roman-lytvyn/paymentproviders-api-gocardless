using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a instalment schedule resource.</summary>
public class InstalmentSchedule
{
    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>ISO 4217 currency code. Currently "AUD", "CAD", "DKK", "EUR", "GBP", "NZD", "SEK" and "USD" are supported.</summary>
    /// <seealso cref="InstalmentScheduleCurrency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Unique identifier, beginning with "IS".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Resources linked to this InstalmentSchedule.</summary>
    [JsonProperty("links")]
    public InstalmentScheduleLinks? Links { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }

    /// <summary>Name of the instalment schedule, up to 100 chars. This name will also be copied to the payments of the instalment schedule if you use schedule-based creation.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>If the status is <c>creation_failed</c>, this property will be populated with validation failures from the individual payments, arranged by the index of the payment that failed.</summary>
    [JsonProperty("payment_errors")]
    public Dictionary<string, object>? PaymentErrors { get; set; }

    /// <summary>One of:</summary>
    /// <seealso cref="InstalmentScheduleStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The total amount of the instalment schedule, defined as the sum of all individual payments, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR). If the requested payment amounts do not sum up correctly, a validation error will be returned.</summary>
    [JsonProperty("total_amount")]
    public long? TotalAmount { get; set; }
}
