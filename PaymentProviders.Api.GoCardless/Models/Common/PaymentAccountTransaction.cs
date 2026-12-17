using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a payment account transaction resource.</summary>
public class PaymentAccountTransaction
{
    /// <summary>Amount, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Balance after transaction, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("balance_after_transaction")]
    public long? BalanceAfterTransaction { get; set; }

    /// <summary>The name of the counterparty of the transaction. The counterparty is the recipient for a credit, or the sender for a debit.</summary>
    [JsonProperty("counterparty_name")]
    public string? CounterpartyName { get; set; }

    /// <summary>The currency of the transaction.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The description of the transaction, if available</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The direction of the transaction. Debits mean money leaving the account (e.g. outbound payment), while credits signify money coming in (e.g. manual top-up).</summary>
    /// <seealso cref="PaymentAccountTransactionDirection"/>
    [JsonProperty("direction")]
    public string? Direction { get; set; }

    /// <summary>The unique ID of the payment account transaction.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Resources linked to this PaymentAccountTransaction.</summary>
    [JsonProperty("links")]
    public PaymentAccountTransactionLinks? Links { get; set; }

    /// <summary>The reference of the transaction. This is typically supplied by the sender.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>The date of when the transaction occurred.</summary>
    [JsonProperty("value_date")]
    public string? ValueDate { get; set; }
}
