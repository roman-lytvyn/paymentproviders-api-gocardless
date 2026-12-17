using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>Subscriptions.ListAsync</c>.</summary>
public class SubscriptionsListOptions
{
    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>Limit to records created within certain times.</summary>
    public IDictionary<string, string>? CreatedAt { get; set; }

    /// <summary>Unique identifier, beginning with "CU".</summary>
    public string? Customer { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    /// <summary>Unique identifier, beginning with "MD". Note that this prefix may not apply to mandates created before 2016.</summary>
    public string? Mandate { get; set; }

    /// <summary>Up to 5 of:</summary>
    public IEnumerable<string>? Status { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("after", After)
            .Add("before", Before)
            .AddDeep("created_at", CreatedAt)
            .Add("customer", Customer)
            .Add("limit", Limit)
            .Add("mandate", Mandate)
            .AddJoined("status", Status)
            .Values;
}
