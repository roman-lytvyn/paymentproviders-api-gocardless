using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of customer bank accounts.</summary>
public class CustomerBankAccountListResponse
{
    /// <summary>The list of customer bank accounts from the response.</summary>
    [JsonProperty("customer_bank_accounts")]
    public List<CustomerBankAccount>? CustomerBankAccounts { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
