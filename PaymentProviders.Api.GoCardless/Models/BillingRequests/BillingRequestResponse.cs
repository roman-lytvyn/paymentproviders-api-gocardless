using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single billing request.</summary>
public class BillingRequestResponse
{
    /// <summary>The billing request from the response.</summary>
    [JsonProperty("billing_requests")]
    public BillingRequest? BillingRequests { get; set; }
}
