using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a payment resource.</summary>
public class Payment
{
    /// <summary>Amount, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Amount refunded, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("amount_refunded")]
    public long? AmountRefunded { get; set; }

    /// <summary>The amount to be deducted from the payment as the OAuth app's fee, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("app_fee")]
    public long? AppFee { get; set; }

    /// <summary>A future date on which the payment should be collected. If not specified, the payment will be collected as soon as possible. If the value is before the mandate's <c>next_possible_charge_date</c> creation will fail. If the value is not a working day it will be rolled forwards to the next available one.</summary>
    [JsonProperty("charge_date")]
    public string? ChargeDate { get; set; }

    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>ISO 4217 currency code. Currently "AUD", "CAD", "DKK", "EUR", "GBP", "NZD", "SEK" and "USD" are supported.</summary>
    /// <seealso cref="PaymentCurrency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>A human-readable description of the payment. This will be included in the notification email GoCardless sends to your customer if your organisation does not send its own notifications (see compliance requirements).</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>This field indicates whether the ACH payment is processed through Faster ACH or standard ACH.</summary>
    [JsonProperty("faster_ach")]
    public bool? FasterAch { get; set; }

    /// <summary>Represents a payment fx resource.</summary>
    [JsonProperty("fx")]
    public PaymentFx? Fx { get; set; }

    /// <summary>Unique identifier, beginning with "PM".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Resources linked to this Payment.</summary>
    [JsonProperty("links")]
    public PaymentLinks? Links { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>An optional reference that will appear on your customer's bank statement. The character limit for this reference is dependent on the scheme. ACH 10 characters Autogiro 11 characters Bacs 10 characters BECS 30 characters BECS NZ 12 characters Betalingsservice 30 characters Faster Payments 18 characters PAD scheme doesn't offer references PayTo 18 characters SEPA 140 characters Note that this reference must be unique (for each merchant) for the BECS scheme as it is a scheme requirement. Restricted: You can only specify a payment reference for Bacs payments (that is, when collecting from the UK) if you're on the GoCardless Plus, Pro or Enterprise packages. Restricted: You can not specify a payment reference for Faster Payments.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>On failure, automatically retry the payment using intelligent retries. Default is <c>false</c>. Important: To be able to use intelligent retries, Success+ needs to be enabled in GoCardless dashboard.</summary>
    [JsonProperty("retry_if_possible")]
    public bool? RetryIfPossible { get; set; }

    /// <summary>A bank payment scheme. Currently "ach", "autogiro", "bacs", "becs", "becs_nz", "betalingsservice", "faster_payments", "pad", "pay_to", "sepa_core", "sepa_credit_transfer" and "sepa_instant_credit_transfer" are supported.</summary>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }

    /// <summary>One of:</summary>
    /// <seealso cref="PaymentStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
