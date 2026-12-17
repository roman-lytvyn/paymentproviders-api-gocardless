using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single billing request template.</summary>
public class BillingRequestTemplateResponse
{
    /// <summary>The billing request template from the response.</summary>
    [JsonProperty("billing_request_templates")]
    public BillingRequestTemplate? BillingRequestTemplates { get; set; }
}
