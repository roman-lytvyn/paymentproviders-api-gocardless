using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>BillingRequests.ListAsync</c>.</summary>
public class BillingRequestsListOptions
{
    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>ID of a customer. If specified, this endpoint will return all requests for the given customer.</summary>
    public string? Customer { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    /// <summary>One of:</summary>
    public string? Status { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("after", After)
            .Add("before", Before)
            .Add("customer", Customer)
            .Add("limit", Limit)
            .Add("status", Status)
            .Values;
}
