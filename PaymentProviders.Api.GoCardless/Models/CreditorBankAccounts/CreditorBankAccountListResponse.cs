using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of creditor bank accounts.</summary>
public class CreditorBankAccountListResponse
{
    /// <summary>The list of creditor bank accounts from the response.</summary>
    [JsonProperty("creditor_bank_accounts")]
    public List<CreditorBankAccount>? CreditorBankAccounts { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
