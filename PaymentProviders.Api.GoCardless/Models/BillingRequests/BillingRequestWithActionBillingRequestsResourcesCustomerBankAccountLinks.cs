using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this BillingRequestWithActionBillingRequestsResourcesCustomerBankAccount</summary>
public class BillingRequestWithActionBillingRequestsResourcesCustomerBankAccountLinks
{
    /// <summary>ID of the customer that owns this bank account.</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }
}
