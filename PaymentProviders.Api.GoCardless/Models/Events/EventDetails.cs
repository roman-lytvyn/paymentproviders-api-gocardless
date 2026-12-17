using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a event detail resource.</summary>
public class EventDetails
{
    /// <summary>When we send a creditor <c>new_payout_currency_added</c> webhook, we also send the bank account id of the new account</summary>
    [JsonProperty("bank_account_id")]
    public string? BankAccountId { get; set; }

    /// <summary>What triggered the event. Note: <c>cause</c> is our simplified and predictable key indicating what triggered the event.</summary>
    [JsonProperty("cause")]
    public string? Cause { get; set; }

    /// <summary>When we send a creditor <c>new_payout_currency_added</c> webhook, we also send the currency of the new account</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Human readable description of the cause. Note: Changes to event descriptions are not considered breaking.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Count of rows in the csv. This is sent for export events</summary>
    [JsonProperty("item_count")]
    public long? ItemCount { get; set; }

    /// <summary>When will_attempt_retry is set to false, this field will contain the reason the payment was not retried. This can be one of:</summary>
    [JsonProperty("not_retried_reason")]
    public string? NotRetriedReason { get; set; }

    /// <summary>Who initiated the event. One of:</summary>
    /// <seealso cref="EventDetailsOrigin"/>
    [JsonProperty("origin")]
    public string? Origin { get; set; }

    /// <summary>When we send a creditor <c>creditor_updated</c> webhook, this tells you which property on the creditor has been updated</summary>
    [JsonProperty("property")]
    public string? Property { get; set; }

    /// <summary>Set when a <c>bank</c> is the origin of the event. This is the reason code received in the report from the customer's bank. See the GoCardless Direct Debit guide for information on the meanings of different reason codes. Note: <c>reason_code</c> is payment scheme-specific and can be inconsistent between banks.</summary>
    [JsonProperty("reason_code")]
    public string? ReasonCode { get; set; }

    /// <summary>A bank payment scheme. Set when a bank is the origin of the event.</summary>
    /// <seealso cref="EventDetailsScheme"/>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }

    /// <summary>Whether the payment will be retried automatically. Set on a payment failed event.</summary>
    [JsonProperty("will_attempt_retry")]
    public bool? WillAttemptRetry { get; set; }
}
