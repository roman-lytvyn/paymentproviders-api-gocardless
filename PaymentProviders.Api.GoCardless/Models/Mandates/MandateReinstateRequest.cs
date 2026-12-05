using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Reinstates a cancelled or expired mandate to the banks. You will receive a <c>resubmission_requested</c> webhook, but after that reinstating the mandate follows the same process as its initial creation, so you will receive a <c>submitted</c> webhook, followed by a <c>reinstated</c> or <c>failed</c> webhook up to two working days later. Any metadata supplied to this endpoint will be stored on the <c>resubmission_requested</c> event it causes.</summary>
public class MandateReinstateRequest
{
    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }
}
