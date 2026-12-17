using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this Event</summary>
public class EventLinks
{
    /// <summary>ID of a bank authorisation.</summary>
    [JsonProperty("bank_authorisation")]
    public string? BankAuthorisation { get; set; }

    /// <summary>ID of a billing request.</summary>
    [JsonProperty("billing_request")]
    public string? BillingRequest { get; set; }

    /// <summary>ID of a billing request flow.</summary>
    [JsonProperty("billing_request_flow")]
    public string? BillingRequestFlow { get; set; }

    /// <summary>If <c>resource_type</c> is <c>creditor</c>, this is the ID of the creditor which has been updated.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }

    /// <summary>ID of a customer.</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }

    /// <summary>ID of a customer bank account.</summary>
    [JsonProperty("customer_bank_account")]
    public string? CustomerBankAccount { get; set; }

    /// <summary>If <c>resource_type</c> is <c>instalment_schedule</c>, this is the ID of the instalment schedule which has been updated.</summary>
    [JsonProperty("instalment_schedule")]
    public string? InstalmentSchedule { get; set; }

    /// <summary>If <c>resource_type</c> is <c>mandates</c>, this is the ID of the mandate which has been updated.</summary>
    [JsonProperty("mandate")]
    public string? Mandate { get; set; }

    /// <summary>This is the id of the mandate request associated to this event</summary>
    [JsonProperty("mandate_request")]
    public string? MandateRequest { get; set; }

    /// <summary>If <c>resource_type</c> is <c>billing_requests</c>, this is the ID of the mandate which has been created.</summary>
    [JsonProperty("mandate_request_mandate")]
    public string? MandateRequestMandate { get; set; }

    /// <summary>This is only included for mandate transfer events, when it is the ID of the customer bank account which the mandate is being transferred to.</summary>
    [JsonProperty("new_customer_bank_account")]
    public string? NewCustomerBankAccount { get; set; }

    /// <summary>This is only included for mandate replaced events, when it is the ID of the new mandate that replaces the existing mandate.</summary>
    [JsonProperty("new_mandate")]
    public string? NewMandate { get; set; }

    /// <summary>If the event is included in a webhook to an OAuth app, this is the ID of the account to which it belongs.</summary>
    [JsonProperty("organisation")]
    public string? Organisation { get; set; }

    /// <summary>If <c>resource_type</c> is <c>outbound_payments</c>, this is the ID of the outbound_payment which has been updated.</summary>
    [JsonProperty("outbound_payment")]
    public string? OutboundPayment { get; set; }

    /// <summary>If this event was caused by another, this is the ID of the cause. For example, if a mandate is cancelled it automatically cancels all pending payments associated with it; in this case, the payment cancellation events would have the ID of the mandate cancellation event in this field.</summary>
    [JsonProperty("parent_event")]
    public string? ParentEvent { get; set; }

    /// <summary>ID of a payer authorisation.</summary>
    [JsonProperty("payer_authorisation")]
    public string? PayerAuthorisation { get; set; }

    /// <summary>If <c>resource_type</c> is <c>payments</c>, this is the ID of the payment which has been updated.</summary>
    [JsonProperty("payment")]
    public string? Payment { get; set; }

    /// <summary>If <c>resource_type</c> is <c>payment_account_transaction</c>, this is the ID of a transaction which has been recorded on the payment account.</summary>
    [JsonProperty("payment_account_transaction")]
    public string? PaymentAccountTransaction { get; set; }

    /// <summary>If <c>resource_type</c> is <c>billing_requests</c>, this is the ID of the payment which has been created for Pay by Bank.</summary>
    [JsonProperty("payment_request_payment")]
    public string? PaymentRequestPayment { get; set; }

    /// <summary>If <c>resource_type</c> is <c>payouts</c>, this is the ID of the payout which has been updated.</summary>
    [JsonProperty("payout")]
    public string? Payout { get; set; }

    /// <summary>This is only included for mandate transfer events, when it is the ID of the customer bank account which the mandate is being transferred from.</summary>
    [JsonProperty("previous_customer_bank_account")]
    public string? PreviousCustomerBankAccount { get; set; }

    /// <summary>If <c>resource_type</c> is <c>refunds</c>, this is the ID of the refund which has been updated.</summary>
    [JsonProperty("refund")]
    public string? Refund { get; set; }

    /// <summary>If <c>resource_type</c> is <c>scheme_identifiers</c>, this is the ID of the scheme_identifier which has been updated.</summary>
    [JsonProperty("scheme_identifier")]
    public string? SchemeIdentifier { get; set; }

    /// <summary>If <c>resource_type</c> is <c>subscription</c>, this is the ID of the subscription which has been updated.</summary>
    [JsonProperty("subscription")]
    public string? Subscription { get; set; }
}
