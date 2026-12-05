using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of customers.</summary>
public class CustomerListResponse
{
    /// <summary>The list of customers from the response.</summary>
    [JsonProperty("customers")]
    public List<Customer>? Customers { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
