using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request with action billing requests mandate request resource.</summary>
public class BillingRequestWithActionBillingRequestsMandateRequest
{
    /// <summary>This field is ACH specific, sometimes referred to as SEC code.</summary>
    /// <seealso cref="BillingRequestWithActionBillingRequestsMandateRequestAuthorisationSource"/>
    [JsonProperty("authorisation_source")]
    public string? AuthorisationSource { get; set; }

    /// <summary>This attribute represents the authorisation type between the payer and merchant. It can be set to <c>one_off</c>, <c>recurring</c> or <c>standing</c> for ACH scheme. And <c>single</c>, <c>recurring</c> and <c>sporadic</c> for PAD scheme. Note: This is only supported for ACH and PAD schemes.</summary>
    [JsonProperty("consent_type")]
    public string? ConsentType { get; set; }

    /// <summary>Constraints that will apply to the mandate_request. (Optional) Specifically required for PayTo and VRP.</summary>
    [JsonProperty("constraints")]
    public BillingRequestWithActionBillingRequestsMandateRequestConstraints? Constraints { get; set; }

    /// <summary>ISO 4217 currency code.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>A human-readable description of the payment and/or mandate. This will be displayed to the payer when authorising the billing request.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>This field will decide how GoCardless handles settlement of funds from the customer.</summary>
    /// <seealso cref="BillingRequestWithActionBillingRequestsMandateRequestFundsSettlement"/>
    [JsonProperty("funds_settlement")]
    public string? FundsSettlement { get; set; }

    /// <summary>Resources linked to this BillingRequestWithActionBillingRequestsMandateRequest.</summary>
    [JsonProperty("links")]
    public BillingRequestWithActionBillingRequestsMandateRequestLinks? Links { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }

    /// <summary>This attribute can be set to true if the payer has indicated that multiple signatures are required for the mandate. As long as every other Billing Request actions have been completed, the payer will receive an email notification containing instructions on how to complete the additional signature. The dual signature flow can only be completed using GoCardless branded pages.</summary>
    [JsonProperty("payer_requested_dual_signature")]
    public bool? PayerRequestedDualSignature { get; set; }

    /// <summary>A bank payment scheme. Currently "ach", "autogiro", "bacs", "becs", "becs_nz", "betalingsservice", "faster_payments", "pad", "pay_to" and "sepa_core" are supported. Optional for mandate only requests - if left blank, the payer will be able to select the currency/scheme to pay with from a list of your available schemes.</summary>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }

    /// <summary>If true, this billing request would be used to set up a mandate solely for moving (or sweeping) money from one account owned by the payer to another account that the payer also owns. This is required for Faster Payments</summary>
    [JsonProperty("sweeping")]
    public bool? Sweeping { get; set; }

    /// <summary>Verification preference for the mandate. One of:</summary>
    /// <seealso cref="BillingRequestWithActionBillingRequestsMandateRequestVerify"/>
    [JsonProperty("verify")]
    public string? Verify { get; set; }
}
