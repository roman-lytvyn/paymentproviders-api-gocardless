using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request template resource.</summary>
public class BillingRequestTemplate
{
    /// <summary>Permanent URL that customers can visit to allow them to complete a flow based on this template, before being returned to the <c>redirect_uri</c>.</summary>
    [JsonProperty("authorisation_url")]
    public string? AuthorisationUrl { get; set; }

    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Unique identifier, beginning with "BRT".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Constraints that will apply to the mandate_request. (Optional) Specifically required for PayTo and VRP.</summary>
    [JsonProperty("mandate_request_constraints")]
    public BillingRequestTemplateMandateRequestConstraints? MandateRequestConstraints { get; set; }

    /// <summary>ISO 4217 currency code.</summary>
    [JsonProperty("mandate_request_currency")]
    public string? MandateRequestCurrency { get; set; }

    /// <summary>A human-readable description of the payment and/or mandate. This will be displayed to the payer when authorising the billing request.</summary>
    [JsonProperty("mandate_request_description")]
    public string? MandateRequestDescription { get; set; }

    /// <summary>Key-value store of custom data that will be applied to the mandate created when this request is fulfilled. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("mandate_request_metadata")]
    public Dictionary<string, string>? MandateRequestMetadata { get; set; }

    /// <summary>A bank payment scheme. Currently "ach", "autogiro", "bacs", "becs", "becs_nz", "betalingsservice", "faster_payments", "pad", "pay_to" and "sepa_core" are supported. Optional for mandate only requests - if left blank, the payer will be able to select the currency/scheme to pay with from a list of your available schemes.</summary>
    [JsonProperty("mandate_request_scheme")]
    public string? MandateRequestScheme { get; set; }

    /// <summary>Verification preference for the mandate.</summary>
    /// <seealso cref="BillingRequestTemplateMandateRequestVerify"/>
    [JsonProperty("mandate_request_verify")]
    public string? MandateRequestVerify { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Name for the template. Provides a friendly human name for the template, as it is shown in the dashboard. Must not exceed 255 characters.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Amount in full.</summary>
    [JsonProperty("payment_request_amount")]
    public string? PaymentRequestAmount { get; set; }

    /// <summary>ISO 4217 currency code. <c>GBP</c> and <c>EUR</c> supported; <c>GBP</c> with your customers in the UK and for <c>EUR</c> with your customers in supported Eurozone countries only.</summary>
    [JsonProperty("payment_request_currency")]
    public string? PaymentRequestCurrency { get; set; }

    /// <summary>A human-readable description of the payment and/or mandate. This will be displayed to the payer when authorising the billing request.</summary>
    [JsonProperty("payment_request_description")]
    public string? PaymentRequestDescription { get; set; }

    /// <summary>Key-value store of custom data that will be applied to the payment created when this request is fulfilled. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("payment_request_metadata")]
    public Dictionary<string, string>? PaymentRequestMetadata { get; set; }

    /// <summary>(Optional) A scheme used for Open Banking payments. Currently <c>faster_payments</c> is supported in the UK (GBP) and <c>sepa_credit_transfer</c> and <c>sepa_instant_credit_transfer</c> are supported in supported Eurozone countries (EUR). For Eurozone countries, <c>sepa_credit_transfer</c> is used as the default. Please be aware that <c>sepa_instant_credit_transfer</c> may incur an additional fee for your customer.</summary>
    [JsonProperty("payment_request_scheme")]
    public string? PaymentRequestScheme { get; set; }

    /// <summary>URL that the payer can be redirected to after completing the request flow.</summary>
    [JsonProperty("redirect_uri")]
    public string? RedirectUri { get; set; }

    /// <summary>Dynamic timestamp recording when this resource was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
