using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>If a billing request is ready to be fulfilled, call this endpoint to cause it to fulfil, executing the payment.</summary>
public class BillingRequestFulfilRequest
{
    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }
}
