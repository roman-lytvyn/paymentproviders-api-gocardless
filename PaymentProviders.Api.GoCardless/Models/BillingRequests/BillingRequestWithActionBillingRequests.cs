using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request with action billing request resource.</summary>
public class BillingRequestWithActionBillingRequests
{
    /// <summary>Request for account information</summary>
    [JsonProperty("account_information_request")]
    public BillingRequestWithActionBillingRequestsAccountInformationRequest? AccountInformationRequest { get; set; }

    /// <summary>List of actions that can be performed before this billing request can be fulfilled.</summary>
    [JsonProperty("actions")]
    public List<BillingRequestWithActionBillingRequestAction>? Actions { get; set; }

    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>(Optional) If true, this billing request can fallback from instant payment to direct debit. Should not be set if GoCardless payment intelligence feature is used.</summary>
    [JsonProperty("fallback_enabled")]
    public bool? FallbackEnabled { get; set; }

    /// <summary>True if the billing request was completed with direct debit.</summary>
    [JsonProperty("fallback_occurred")]
    public bool? FallbackOccurred { get; set; }

    /// <summary>Unique identifier, beginning with "BRQ".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Request for an instalment schedule. Has to contain either <c>instalments_with_schedule</c> object or an array of <c>instalments_with_dates</c> objects</summary>
    [JsonProperty("instalment_schedule_request")]
    public BillingRequestWithActionBillingRequestsInstalmentScheduleRequest? InstalmentScheduleRequest { get; set; }

    /// <summary>Resources linked to this BillingRequestWithActionBillingRequests.</summary>
    [JsonProperty("links")]
    public BillingRequestWithActionBillingRequestsLinks? Links { get; set; }

    /// <summary>Request for a mandate</summary>
    [JsonProperty("mandate_request")]
    public BillingRequestWithActionBillingRequestsMandateRequest? MandateRequest { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }

    /// <summary>Specifies the context or scenario in which the payment is being made. Defines whether the payment is for advance/arrears billing, point of sale transactions, ecommerce, or account transfers. This helps banks and payment processors understand the payment scenario and apply appropriate processing rules and risk controls.</summary>
    /// <seealso cref="BillingRequestWithActionBillingRequestsPaymentContextCode"/>
    [JsonProperty("payment_context_code")]
    public string? PaymentContextCode { get; set; }

    /// <summary>Specifies the underlying purpose of the payment. Defines the specific reason or type of service/goods the payment relates to, improving straight-through processing and compliance. See VRP Commercial Payment Purpose Codes for the complete list of valid codes.</summary>
    [JsonProperty("payment_purpose_code")]
    public string? PaymentPurposeCode { get; set; }

    /// <summary>Request for a one-off strongly authorised payment</summary>
    [JsonProperty("payment_request")]
    public BillingRequestWithActionBillingRequestsPaymentRequest? PaymentRequest { get; set; }

    /// <summary>Specifies the high-level purpose/category of a mandate and/or payment using a set of pre-defined categories. Provides context on the nature and reason for the payment to facilitate processing and compliance. See Billing Request Purpose Codes for the complete list of valid codes.</summary>
    /// <seealso cref="BillingRequestWithActionBillingRequestsPurposeCode"/>
    [JsonProperty("purpose_code")]
    public string? PurposeCode { get; set; }

    /// <summary>Represents a billing request with action billing requests resource resource.</summary>
    [JsonProperty("resources")]
    public BillingRequestWithActionBillingRequestsResources? Resources { get; set; }

    /// <summary>One of:</summary>
    /// <seealso cref="BillingRequestWithActionBillingRequestsStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Request for a subscription</summary>
    [JsonProperty("subscription_request")]
    public BillingRequestWithActionBillingRequestsSubscriptionRequest? SubscriptionRequest { get; set; }
}
