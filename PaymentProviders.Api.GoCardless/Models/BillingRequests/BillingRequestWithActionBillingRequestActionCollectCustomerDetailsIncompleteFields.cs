using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request with action billing request action collect customer details incomplete field resource.</summary>
public class BillingRequestWithActionBillingRequestActionCollectCustomerDetailsIncompleteFields
{
    [JsonProperty("customer")]
    public List<string>? Customer { get; set; }

    [JsonProperty("customer_billing_detail")]
    public List<string>? CustomerBillingDetail { get; set; }
}
