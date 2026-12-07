using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Retries a failed payment if the underlying mandate is active. You will receive a <c>resubmission_requested</c> webhook, but after that retrying the payment follows the same process as its initial creation, so you will receive a <c>submitted</c> webhook, followed by a <c>confirmed</c> or <c>failed</c> event. Any metadata supplied to this endpoint will be stored against the payment submission event it causes.</summary>
public class PaymentRetryRequest
{
    /// <summary>A future date on which the payment should be collected. If not specified, the payment will be collected as soon as possible. If the value is before the mandate's <c>next_possible_charge_date</c> creation will fail. If the value is not a working day it will be rolled forwards to the next available one.</summary>
    [JsonProperty("charge_date")]
    public string? ChargeDate { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }
}
