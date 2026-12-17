using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request with action billing requests payment request resource.</summary>
public class BillingRequestWithActionBillingRequestsPaymentRequest
{
    /// <summary>Amount in minor unit (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>The amount to be deducted from the payment as an app fee, to be paid to the partner integration which created the billing request, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("app_fee")]
    public long? AppFee { get; set; }

    /// <summary>ISO 4217 currency code. <c>GBP</c> and <c>EUR</c> supported; <c>GBP</c> with your customers in the UK and for <c>EUR</c> with your customers in supported Eurozone countries only.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>A human-readable description of the payment and/or mandate. This will be displayed to the payer when authorising the billing request.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>This field will decide how GoCardless handles settlement of funds from the customer.</summary>
    /// <seealso cref="BillingRequestWithActionBillingRequestsPaymentRequestFundsSettlement"/>
    [JsonProperty("funds_settlement")]
    public string? FundsSettlement { get; set; }

    /// <summary>Resources linked to this BillingRequestWithActionBillingRequestsPaymentRequest.</summary>
    [JsonProperty("links")]
    public BillingRequestWithActionBillingRequestsPaymentRequestLinks? Links { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>A custom payment reference defined by the merchant. It is only available for payments on the PayTo scheme or payments using the Direct Funds settlement model on the Faster Payments scheme.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>On failure, automatically retry the payment using intelligent retries. Default is <c>false</c>. Important: To be able to use intelligent retries, Success+ needs to be enabled in GoCardless dashboard.</summary>
    [JsonProperty("retry_if_possible")]
    public bool? RetryIfPossible { get; set; }

    /// <summary>(Optional) A scheme used for Open Banking payments. Currently <c>faster_payments</c> is supported in the UK (GBP) and <c>sepa_credit_transfer</c> and <c>sepa_instant_credit_transfer</c> are supported in supported Eurozone countries (EUR). For Eurozone countries, <c>sepa_credit_transfer</c> is used as the default. Please be aware that <c>sepa_instant_credit_transfer</c> may incur an additional fee for your customer.</summary>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }
}
