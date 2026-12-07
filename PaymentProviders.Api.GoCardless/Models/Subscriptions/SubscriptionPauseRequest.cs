using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Pause a subscription object. No payments will be created until it is resumed.</summary>
public class SubscriptionPauseRequest
{
    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>The number of cycles to pause a subscription for. A cycle is one duration of <c>interval</c> and <c>interval_unit</c>. This should be a non zero positive value. For AUD subscriptions with <c>interval_unit: weekly</c> the minimum value varies between <c>3</c> &amp;amp; <c>4</c> because of the mandatory minimum waiting period. For NZD subscriptions with <c>interval_unit: weekly</c> the minimum value is <c>2</c> because of the mandatory minimum waiting period.</summary>
    [JsonProperty("pause_cycles")]
    public long? PauseCycles { get; set; }
}
