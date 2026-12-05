using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single billing request flow.</summary>
public class BillingRequestFlowResponse
{
    /// <summary>The billing request flow from the response.</summary>
    [JsonProperty("billing_request_flows")]
    public BillingRequestFlow? BillingRequestFlows { get; set; }
}
