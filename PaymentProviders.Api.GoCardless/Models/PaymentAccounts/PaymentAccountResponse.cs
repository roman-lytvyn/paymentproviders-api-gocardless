using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single payment account.</summary>
public class PaymentAccountResponse
{
    /// <summary>The payment account from the response.</summary>
    [JsonProperty("payment_accounts")]
    public PaymentAccount? PaymentAccounts { get; set; }
}
