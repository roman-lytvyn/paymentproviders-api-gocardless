using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>Payouts.ListAsync</c>.</summary>
public class PayoutsListOptions
{
    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>Limit to records created within certain times.</summary>
    public IDictionary<string, string>? CreatedAt { get; set; }

    /// <summary>Unique identifier, beginning with "CR".</summary>
    public string? Creditor { get; set; }

    /// <summary>Unique identifier, beginning with "BA".</summary>
    public string? CreditorBankAccount { get; set; }

    /// <summary>ISO 4217 currency code. Currently "AUD", "CAD", "DKK", "EUR", "GBP", "NZD", "SEK" and "USD" are supported.</summary>
    /// <seealso cref="PayoutsListCurrency"/>
    public string? Currency { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters. Note: This should not be used for storing PII data.</summary>
    public IDictionary<string, string>? Metadata { get; set; }

    /// <summary>Whether a payout contains merchant revenue or partner fees.</summary>
    /// <seealso cref="PayoutsListPayoutType"/>
    public string? PayoutType { get; set; }

    /// <summary>Reference which appears on the creditor's bank statement.</summary>
    public string? Reference { get; set; }

    /// <summary>One of:</summary>
    /// <seealso cref="PayoutsListStatus"/>
    public string? Status { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("after", After)
            .Add("before", Before)
            .AddDeep("created_at", CreatedAt)
            .Add("creditor", Creditor)
            .Add("creditor_bank_account", CreditorBankAccount)
            .Add("currency", Currency)
            .Add("limit", Limit)
            .AddDeep("metadata", Metadata)
            .Add("payout_type", PayoutType)
            .Add("reference", Reference)
            .Add("status", Status)
            .Values;
}
