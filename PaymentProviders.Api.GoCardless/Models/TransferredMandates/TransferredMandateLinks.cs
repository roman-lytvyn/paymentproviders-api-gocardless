using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this TransferredMandate</summary>
public class TransferredMandateLinks
{
    /// <summary>The ID of the updated customer_bank_account</summary>
    [JsonProperty("customer_bank_account")]
    public string? CustomerBankAccount { get; set; }

    /// <summary>The ID of the transferred mandate</summary>
    [JsonProperty("mandate")]
    public string? Mandate { get; set; }
}
