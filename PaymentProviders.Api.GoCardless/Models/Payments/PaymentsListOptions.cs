using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>Payments.ListAsync</c>.</summary>
public class PaymentsListOptions
{
    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    public IDictionary<string, string>? ChargeDate { get; set; }

    /// <summary>Limit to records created within certain times.</summary>
    public IDictionary<string, string>? CreatedAt { get; set; }

    /// <summary>ID of a creditor to filter payments by. If you pass this parameter, you cannot also pass <c>customer</c>.</summary>
    public string? Creditor { get; set; }

    /// <summary>ISO 4217 currency code. Currently "AUD", "CAD", "DKK", "EUR", "GBP", "NZD", "SEK" and "USD" are supported.</summary>
    /// <seealso cref="PaymentsListCurrency"/>
    public string? Currency { get; set; }

    /// <summary>ID of a customer to filter payments by. If you pass this parameter, you cannot also pass <c>creditor</c>.</summary>
    public string? Customer { get; set; }

    /// <summary>Includes linked resources in the response. Use <c>customer</c> to embed customer details, or <c>mandate</c> to embed mandate details.</summary>
    /// <seealso cref="PaymentsListInclude"/>
    public IEnumerable<string>? Include { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    /// <summary>Unique identifier, beginning with "MD". Note that this prefix may not apply to mandates created before 2016.</summary>
    public string? Mandate { get; set; }

    /// <summary>A bank payment scheme. Currently "ach", "autogiro", "bacs", "becs", "becs_nz", "betalingsservice", "faster_payments", "pad", "pay_to", "sepa_core", "sepa_credit_transfer" and "sepa_instant_credit_transfer" are supported.</summary>
    public string? Scheme { get; set; }

    /// <summary>The direction to sort in. One of:</summary>
    /// <seealso cref="PaymentsListSortDirection"/>
    public string? SortDirection { get; set; }

    /// <summary>Field by which to sort records. One of:</summary>
    /// <seealso cref="PaymentsListSortField"/>
    public string? SortField { get; set; }

    /// <summary>One of:</summary>
    /// <seealso cref="PaymentsListStatus"/>
    public string? Status { get; set; }

    /// <summary>Unique identifier, beginning with "SB".</summary>
    public string? Subscription { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("after", After)
            .Add("before", Before)
            .AddDeep("charge_date", ChargeDate)
            .AddDeep("created_at", CreatedAt)
            .Add("creditor", Creditor)
            .Add("currency", Currency)
            .Add("customer", Customer)
            .AddJoined("include", Include)
            .Add("limit", Limit)
            .Add("mandate", Mandate)
            .Add("scheme", Scheme)
            .Add("sort_direction", SortDirection)
            .Add("sort_field", SortField)
            .Add("status", Status)
            .Add("subscription", Subscription)
            .Values;
}
