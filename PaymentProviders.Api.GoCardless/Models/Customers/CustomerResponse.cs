using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single customer.</summary>
public class CustomerResponse
{
    /// <summary>The customer from the response.</summary>
    [JsonProperty("customers")]
    public Customer? Customers { get; set; }
}
