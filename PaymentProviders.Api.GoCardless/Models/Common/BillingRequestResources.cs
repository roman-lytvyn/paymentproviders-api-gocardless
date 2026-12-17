using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request resource resource.</summary>
public class BillingRequestResources
{
    /// <summary>Embedded customer</summary>
    [JsonProperty("customer")]
    public BillingRequestResourcesCustomer? Customer { get; set; }

    /// <summary>Embedded customer bank account, only if a bank account is linked</summary>
    [JsonProperty("customer_bank_account")]
    public BillingRequestResourcesCustomerBankAccount? CustomerBankAccount { get; set; }

    /// <summary>Embedded customer billing detail</summary>
    [JsonProperty("customer_billing_detail")]
    public BillingRequestResourcesCustomerBillingDetail? CustomerBillingDetail { get; set; }

    /// <summary>Embedded mandate, only once the mandate request has been fulfilled</summary>
    [JsonProperty("mandate")]
    public BillingRequestResourcesMandate? Mandate { get; set; }
}
