using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this Payout</summary>
public class PayoutLinks
{
    /// <summary>ID of creditor who will receive this payout, i.e. the owner of the <c>creditor_bank_account</c>.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }

    /// <summary>ID of bank account which this will be sent to.</summary>
    [JsonProperty("creditor_bank_account")]
    public string? CreditorBankAccount { get; set; }
}
