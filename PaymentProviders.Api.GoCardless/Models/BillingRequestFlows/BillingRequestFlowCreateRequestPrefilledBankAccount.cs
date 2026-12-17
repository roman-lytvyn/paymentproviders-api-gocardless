using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Bank account information used to prefill the payment page so your customer doesn't have to re-type details you already hold about them. It will be stored unvalidated and the customer will be able to review and amend it before completing the form.</summary>
public class BillingRequestFlowCreateRequestPrefilledBankAccount
{
    /// <summary>Bank account type for USD-denominated bank accounts. Must not be provided for bank accounts in other currencies. See local details for more information.</summary>
    /// <seealso cref="BillingRequestFlowCreateRequestPrefilledBankAccountAccountType"/>
    [JsonProperty("account_type")]
    public string? AccountType { get; set; }
}
