using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request with action billing request action collect customer detail resource.</summary>
public class BillingRequestWithActionBillingRequestActionCollectCustomerDetails
{
    /// <summary>Default customer country code, as determined by scheme and payer location</summary>
    [JsonProperty("default_country_code")]
    public string? DefaultCountryCode { get; set; }

    /// <summary>Represents a billing request with action billing request action collect customer details incomplete field resource.</summary>
    [JsonProperty("incomplete_fields")]
    public BillingRequestWithActionBillingRequestActionCollectCustomerDetailsIncompleteFields? IncompleteFields { get; set; }
}
