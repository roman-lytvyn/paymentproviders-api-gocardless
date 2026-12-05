using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single payment account transaction.</summary>
public class PaymentAccountTransactionResponse
{
    /// <summary>The payment account transaction from the response.</summary>
    [JsonProperty("payment_account_transactions")]
    public PaymentAccountTransaction? PaymentAccountTransactions { get; set; }
}
