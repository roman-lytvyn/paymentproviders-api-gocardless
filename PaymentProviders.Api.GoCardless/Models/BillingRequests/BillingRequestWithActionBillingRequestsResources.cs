using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request with action billing requests resource resource.</summary>
public class BillingRequestWithActionBillingRequestsResources
{
    /// <summary>Embedded customer</summary>
    [JsonProperty("customer")]
    public BillingRequestWithActionBillingRequestsResourcesCustomer? Customer { get; set; }

    /// <summary>Embedded customer bank account, only if a bank account is linked</summary>
    [JsonProperty("customer_bank_account")]
    public BillingRequestWithActionBillingRequestsResourcesCustomerBankAccount? CustomerBankAccount { get; set; }

    /// <summary>Embedded customer billing detail</summary>
    [JsonProperty("customer_billing_detail")]
    public BillingRequestWithActionBillingRequestsResourcesCustomerBillingDetail? CustomerBillingDetail { get; set; }

    /// <summary>Embedded mandate, only once the mandate request has been fulfilled</summary>
    [JsonProperty("mandate")]
    public BillingRequestWithActionBillingRequestsResourcesMandate? Mandate { get; set; }
}
