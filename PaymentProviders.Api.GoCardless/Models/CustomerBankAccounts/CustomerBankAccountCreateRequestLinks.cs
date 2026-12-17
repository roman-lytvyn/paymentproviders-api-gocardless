using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class CustomerBankAccountCreateRequestLinks
{
    /// <summary>ID of the customer that owns this bank account.</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }

    /// <summary>ID of a customer bank account token to use in place of bank account parameters.</summary>
    [JsonProperty("customer_bank_account_token")]
    public string? CustomerBankAccountToken { get; set; }
}
