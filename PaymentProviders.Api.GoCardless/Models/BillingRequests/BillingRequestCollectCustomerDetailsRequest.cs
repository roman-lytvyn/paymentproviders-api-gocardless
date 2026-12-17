using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>If the billing request has a pending <c>collect_customer_details</c> action, this endpoint can be used to collect the details in order to complete it.</summary>
public class BillingRequestCollectCustomerDetailsRequest
{
    [JsonProperty("customer")]
    public BillingRequestCollectCustomerDetailsRequestCustomer? Customer { get; set; }

    [JsonProperty("customer_billing_detail")]
    public BillingRequestCollectCustomerDetailsRequestCustomerBillingDetail? CustomerBillingDetail { get; set; }
}
