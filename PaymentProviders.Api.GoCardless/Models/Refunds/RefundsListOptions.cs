using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>Refunds.ListAsync</c>.</summary>
public class RefundsListOptions
{
    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>Limit to records created within certain times.</summary>
    public IDictionary<string, string>? CreatedAt { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    /// <summary>Unique identifier, beginning with "MD". Note that this prefix may not apply to mandates created before 2016.</summary>
    public string? Mandate { get; set; }

    /// <summary>Unique identifier, beginning with "PM".</summary>
    public string? Payment { get; set; }

    /// <summary>Whether a refund was issued against a mandate or a payment. One of:</summary>
    /// <seealso cref="RefundsListRefundType"/>
    public string? RefundType { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("after", After)
            .Add("before", Before)
            .AddDeep("created_at", CreatedAt)
            .Add("limit", Limit)
            .Add("mandate", Mandate)
            .Add("payment", Payment)
            .Add("refund_type", RefundType)
            .Values;
}
