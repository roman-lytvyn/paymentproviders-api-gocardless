using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>OutboundPaymentImports.ListAsync</c>.</summary>
public class OutboundPaymentImportsListOptions
{
    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>Limit to records created within certain times.</summary>
    public IDictionary<string, string>? CreatedAt { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    /// <summary>The status of the outbound payment import.</summary>
    /// <seealso cref="OutboundPaymentImportsListStatus"/>
    public string? Status { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("after", After)
            .Add("before", Before)
            .AddDeep("created_at", CreatedAt)
            .Add("limit", Limit)
            .Add("status", Status)
            .Values;
}
