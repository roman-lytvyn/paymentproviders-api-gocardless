using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Important: All properties associated with <c>subscription_request</c> and <c>instalment_schedule_request</c> are only supported for ACH and PAD schemes.</summary>
public class BillingRequestCreateRequest
{
    [JsonProperty("account_information_request")]
    public BillingRequestCreateRequestAccountInformationRequest? AccountInformationRequest { get; set; }

    /// <summary>(Optional) If true, this billing request can fallback from instant payment to direct debit. Should not be set if GoCardless payment intelligence feature is used.</summary>
    [JsonProperty("fallback_enabled")]
    public bool? FallbackEnabled { get; set; }

    [JsonProperty("instalment_schedule_request")]
    public BillingRequestCreateRequestInstalmentScheduleRequest? InstalmentScheduleRequest { get; set; }

    /// <summary>Linked resources.</summary>
    [JsonProperty("links")]
    public BillingRequestCreateRequestLinks? Links { get; set; }

    [JsonProperty("mandate_request")]
    public BillingRequestCreateRequestMandateRequest? MandateRequest { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Specifies the context or scenario in which the payment is being made. Defines whether the payment is for advance/arrears billing, point of sale transactions, ecommerce, or account transfers. This helps banks and payment processors understand the payment scenario and apply appropriate processing rules and risk controls.</summary>
    /// <seealso cref="BillingRequestCreateRequestPaymentContextCode"/>
    [JsonProperty("payment_context_code")]
    public string? PaymentContextCode { get; set; }

    /// <summary>Specifies the underlying purpose of the payment. Defines the specific reason or type of service/goods the payment relates to, improving straight-through processing and compliance. See VRP Commercial Payment Purpose Codes for the complete list of valid codes.</summary>
    [JsonProperty("payment_purpose_code")]
    public string? PaymentPurposeCode { get; set; }

    [JsonProperty("payment_request")]
    public BillingRequestCreateRequestPaymentRequest? PaymentRequest { get; set; }

    /// <summary>Specifies the high-level purpose/category of a mandate and/or payment using a set of pre-defined categories. Provides context on the nature and reason for the payment to facilitate processing and compliance. See Billing Request Purpose Codes for the complete list of valid codes.</summary>
    /// <seealso cref="BillingRequestCreateRequestPurposeCode"/>
    [JsonProperty("purpose_code")]
    public string? PurposeCode { get; set; }

    [JsonProperty("subscription_request")]
    public BillingRequestCreateRequestSubscriptionRequest? SubscriptionRequest { get; set; }
}
