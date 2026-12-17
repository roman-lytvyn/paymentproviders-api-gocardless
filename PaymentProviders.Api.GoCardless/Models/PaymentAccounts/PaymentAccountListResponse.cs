using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of payment accounts.</summary>
public class PaymentAccountListResponse
{
    /// <summary>The list of payment accounts from the response.</summary>
    [JsonProperty("payment_accounts")]
    public List<PaymentAccount>? PaymentAccounts { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
