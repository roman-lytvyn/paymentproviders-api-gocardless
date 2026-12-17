using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this PaymentAccountTransaction</summary>
public class PaymentAccountTransactionLinks
{
    /// <summary>ID of the outbound_payment linked to the transaction</summary>
    [JsonProperty("outbound_payment")]
    public string? OutboundPayment { get; set; }

    /// <summary>ID of the payment bank account.</summary>
    [JsonProperty("payment_bank_account")]
    public string? PaymentBankAccount { get; set; }

    /// <summary>ID of the payout linked to the transaction.</summary>
    [JsonProperty("payout")]
    public string? Payout { get; set; }
}
