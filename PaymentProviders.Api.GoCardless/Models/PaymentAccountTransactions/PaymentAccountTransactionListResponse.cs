using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of payment account transactions.</summary>
public class PaymentAccountTransactionListResponse
{
    /// <summary>The list of payment account transactions from the response.</summary>
    [JsonProperty("payment_account_transactions")]
    public List<PaymentAccountTransaction>? PaymentAccountTransactions { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
