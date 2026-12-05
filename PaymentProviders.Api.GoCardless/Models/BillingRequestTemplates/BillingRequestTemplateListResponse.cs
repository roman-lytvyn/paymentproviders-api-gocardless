using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of billing request templates.</summary>
public class BillingRequestTemplateListResponse
{
    /// <summary>The list of billing request templates from the response.</summary>
    [JsonProperty("billing_request_templates")]
    public List<BillingRequestTemplate>? BillingRequestTemplates { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
