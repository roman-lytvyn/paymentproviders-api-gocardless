using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

public class BillingRequestWithActionCreateWithActionsRequestActionsCollectCustomerDetails
{
    [JsonProperty("customer")]
    public BillingRequestWithActionCreateWithActionsRequestActionsCollectCustomerDetailsCustomer? Customer { get; set; }

    [JsonProperty("customer_billing_detail")]
    public BillingRequestWithActionCreateWithActionsRequestActionsCollectCustomerDetailsCustomerBillingDetail? CustomerBillingDetail { get; set; }
}
