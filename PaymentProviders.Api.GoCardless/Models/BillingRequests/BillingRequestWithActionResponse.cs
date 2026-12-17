using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single billing request with action.</summary>
public class BillingRequestWithActionResponse
{
    /// <summary>The billing request with action from the response.</summary>
    [JsonProperty("billing_request_with_actions")]
    public BillingRequestWithAction? BillingRequestWithActions { get; set; }
}
