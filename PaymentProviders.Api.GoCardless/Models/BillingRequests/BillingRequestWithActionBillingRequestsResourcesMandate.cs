using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request with action billing requests resources mandate resource.</summary>
public class BillingRequestWithActionBillingRequestsResourcesMandate
{
    /// <summary>Unique identifier, beginning with "MD". Note that this prefix may not apply to mandates created before 2016.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Unique reference. Different schemes have different length and character set requirements. GoCardless will generate a unique reference satisfying the different scheme requirements if this field is left blank.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
