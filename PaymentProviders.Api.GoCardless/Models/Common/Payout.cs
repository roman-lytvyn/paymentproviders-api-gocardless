using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a payout resource.</summary>
public class Payout
{
    /// <summary>Amount in minor unit (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Date the payout is due to arrive in the creditor's bank account. One of:</summary>
    [JsonProperty("arrival_date")]
    public string? ArrivalDate { get; set; }

    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>ISO 4217 currency code. Currently "AUD", "CAD", "DKK", "EUR", "GBP", "NZD", "SEK" and "USD" are supported.</summary>
    /// <seealso cref="PayoutCurrency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Fees that have already been deducted from the payout amount in minor unit (e.g. pence in GBP, cents in EUR), inclusive of tax if applicable. For each <c>late_failure_settled</c> or <c>chargeback_settled</c> action, we refund the transaction fees in a payout. This means that a payout can have a negative <c>deducted_fees</c> value. This field is calculated as <c>(GoCardless fees + app fees + surcharge fees) - (refunded fees)</c> If the merchant is invoiced for fees separately from the payout, then <c>deducted_fees</c> will be 0.</summary>
    [JsonProperty("deducted_fees")]
    public long? DeductedFees { get; set; }

    /// <summary>Represents a payout fx resource.</summary>
    [JsonProperty("fx")]
    public PayoutFx? Fx { get; set; }

    /// <summary>Unique identifier, beginning with "PO".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Resources linked to this Payout.</summary>
    [JsonProperty("links")]
    public PayoutLinks? Links { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters. Note: This should not be used for storing PII data.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Whether a payout contains merchant revenue or partner fees.</summary>
    /// <seealso cref="PayoutPayoutType"/>
    [JsonProperty("payout_type")]
    public string? PayoutType { get; set; }

    /// <summary>Reference which appears on the creditor's bank statement.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>One of:</summary>
    /// <seealso cref="PayoutStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>ISO 4217 code for the currency in which tax is paid out to the tax authorities of your tax jurisdiction. Currently “EUR”, “GBP”, for French or British merchants, this will be <c>null</c> if tax is not applicable beta</summary>
    [JsonProperty("tax_currency")]
    public string? TaxCurrency { get; set; }
}
