using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>Balances.ListAsync</c>.</summary>
public class BalancesListOptions
{
    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>ID of a creditor.</summary>
    public string? Creditor { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("after", After)
            .Add("before", Before)
            .Add("creditor", Creditor)
            .Add("limit", Limit)
            .Values;
}
