using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this BillingRequestWithActionBillingRequests</summary>
public class BillingRequestWithActionBillingRequestsLinks
{
    /// <summary>(Optional) ID of associated account information request</summary>
    [JsonProperty("account_information_request")]
    public string? AccountInformationRequest { get; set; }

    /// <summary>(Optional) ID of the bank authorisation that was used to verify this request.</summary>
    [JsonProperty("bank_authorisation")]
    public string? BankAuthorisation { get; set; }

    /// <summary>ID of the associated creditor.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }

    /// <summary>ID of the customer that will be used for this request</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }

    /// <summary>(Optional) ID of the customer_bank_account that will be used for this request</summary>
    [JsonProperty("customer_bank_account")]
    public string? CustomerBankAccount { get; set; }

    /// <summary>ID of the customer billing detail that will be used for this request</summary>
    [JsonProperty("customer_billing_detail")]
    public string? CustomerBillingDetail { get; set; }

    /// <summary>(Optional) ID of the associated instalment schedule request</summary>
    [JsonProperty("instalment_schedule_request")]
    public string? InstalmentScheduleRequest { get; set; }

    /// <summary>(Optional) ID of the instalment_schedule that was created from this instalment schedule request.</summary>
    [JsonProperty("instalment_schedule_request_instalment_schedule")]
    public string? InstalmentScheduleRequestInstalmentSchedule { get; set; }

    /// <summary>(Optional) ID of the associated mandate request</summary>
    [JsonProperty("mandate_request")]
    public string? MandateRequest { get; set; }

    /// <summary>(Optional) ID of the mandate that was created from this mandate request. this mandate request.</summary>
    [JsonProperty("mandate_request_mandate")]
    public string? MandateRequestMandate { get; set; }

    /// <summary>ID of the associated organisation.</summary>
    [JsonProperty("organisation")]
    public string? Organisation { get; set; }

    /// <summary>(Optional) ID of the associated payment provider</summary>
    [JsonProperty("payment_provider")]
    public string? PaymentProvider { get; set; }

    /// <summary>(Optional) ID of the associated payment request</summary>
    [JsonProperty("payment_request")]
    public string? PaymentRequest { get; set; }

    /// <summary>(Optional) ID of the payment that was created from this payment request.</summary>
    [JsonProperty("payment_request_payment")]
    public string? PaymentRequestPayment { get; set; }

    /// <summary>(Optional) ID of the associated subscription request</summary>
    [JsonProperty("subscription_request")]
    public string? SubscriptionRequest { get; set; }

    /// <summary>(Optional) ID of the subscription that was created from this subscription request.</summary>
    [JsonProperty("subscription_request_subscription")]
    public string? SubscriptionRequestSubscription { get; set; }
}
