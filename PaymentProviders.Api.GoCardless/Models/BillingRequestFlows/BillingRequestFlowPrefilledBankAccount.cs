using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request flow prefilled bank account resource.</summary>
public class BillingRequestFlowPrefilledBankAccount
{
    /// <summary>Bank account type for USD-denominated bank accounts. Must not be provided for bank accounts in other currencies. See local details for more information.</summary>
    /// <seealso cref="BillingRequestFlowPrefilledBankAccountAccountType"/>
    [JsonProperty("account_type")]
    public string? AccountType { get; set; }
}
