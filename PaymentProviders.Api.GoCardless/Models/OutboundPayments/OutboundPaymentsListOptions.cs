using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>OutboundPayments.ListAsync</c>.</summary>
public class OutboundPaymentsListOptions
{
    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>The beginning of query period</summary>
    public string? CreatedFrom { get; set; }

    /// <summary>The end of query period</summary>
    public string? CreatedTo { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    /// <summary>One of:</summary>
    /// <seealso cref="OutboundPaymentsListStatus"/>
    public string? Status { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("after", After)
            .Add("before", Before)
            .Add("created_from", CreatedFrom)
            .Add("created_to", CreatedTo)
            .Add("limit", Limit)
            .Add("status", Status)
            .Values;
}
