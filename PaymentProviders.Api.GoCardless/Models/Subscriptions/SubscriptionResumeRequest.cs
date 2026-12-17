using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resume a subscription object. Payments will start to be created again based on the subscriptions recurrence rules. The <c>charge_date</c> on the next payment will be the same as the subscriptions <c>earliest_charge_date_after_resume</c></summary>
public class SubscriptionResumeRequest
{
    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }
}
