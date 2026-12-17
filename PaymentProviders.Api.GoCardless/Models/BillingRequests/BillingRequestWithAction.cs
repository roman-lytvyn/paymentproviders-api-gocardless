using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request with action resource.</summary>
public class BillingRequestWithAction
{
    /// <summary>Bank authorisation resource, or null if no bank authorisation was created.</summary>
    [JsonProperty("bank_authorisations")]
    public BillingRequestWithActionBankAuthorisations? BankAuthorisations { get; set; }

    /// <summary>Billing Requests help create resources that require input or action from a customer. An example of required input might be additional customer billing details, while an action would be asking a customer to authorise a payment using their mobile banking app.</summary>
    [JsonProperty("billing_requests")]
    public BillingRequestWithActionBillingRequests? BillingRequests { get; set; }
}
