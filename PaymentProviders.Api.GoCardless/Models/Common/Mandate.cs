using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a mandate resource.</summary>
public class Mandate
{
    /// <summary>This field is ACH specific, sometimes referred to as SEC code.</summary>
    /// <seealso cref="MandateAuthorisationSource"/>
    [JsonProperty("authorisation_source")]
    public string? AuthorisationSource { get; set; }

    /// <summary>(Optional) Payto and VRP Scheme specific information</summary>
    [JsonProperty("consent_parameters")]
    public MandateConsentParameters? ConsentParameters { get; set; }

    /// <summary>(Optional) Specifies the type of authorisation agreed between the payer and merchant. It can be set to one-off, recurring or standing for ACH, or single, recurring and sporadic for PAD.</summary>
    /// <seealso cref="MandateConsentType"/>
    [JsonProperty("consent_type")]
    public string? ConsentType { get; set; }

    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>This field will decide how GoCardless handles settlement of funds from the customer.</summary>
    /// <seealso cref="MandateFundsSettlement"/>
    [JsonProperty("funds_settlement")]
    public string? FundsSettlement { get; set; }

    /// <summary>Unique identifier, beginning with "MD". Note that this prefix may not apply to mandates created before 2016.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Resources linked to this Mandate.</summary>
    [JsonProperty("links")]
    public MandateLinks? Links { get; set; }

    /// <summary>Mandate type</summary>
    /// <seealso cref="MandateMandateType"/>
    [JsonProperty("mandate_type")]
    public string? MandateType { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>The earliest date that can be used as a <c>charge_date</c> on any newly created payment for this mandate. This value will change over time.</summary>
    [JsonProperty("next_possible_charge_date")]
    public string? NextPossibleChargeDate { get; set; }

    /// <summary>If this is an ACH mandate, the earliest date that can be used as a <c>charge_date</c> on any newly created payment to be charged through standard ACH, rather than Faster ACH. This value will change over time.</summary>
    [JsonProperty("next_possible_standard_ach_charge_date")]
    public string? NextPossibleStandardAchChargeDate { get; set; }

    /// <summary>Boolean value showing whether payments and subscriptions under this mandate require approval via an automated email before being processed.</summary>
    [JsonProperty("payments_require_approval")]
    public bool? PaymentsRequireApproval { get; set; }

    /// <summary>Unique reference. Different schemes have different length and character set requirements. GoCardless will generate a unique reference satisfying the different scheme requirements if this field is left blank.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>Bank payment scheme to which this mandate and associated payments are submitted. Can be supplied or automatically detected from the customer's bank account.</summary>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }

    /// <summary>One of:</summary>
    /// <seealso cref="MandateStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Timestamp recording when this mandate was verified.</summary>
    [JsonProperty("verified_at")]
    public string? VerifiedAt { get; set; }
}
