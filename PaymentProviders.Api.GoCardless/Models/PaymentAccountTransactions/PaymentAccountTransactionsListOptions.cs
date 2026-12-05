using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>PaymentAccountTransactions.ListAsync</c>.</summary>
public class PaymentAccountTransactionsListOptions
{
    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>The direction of the transaction. Debits mean money leaving the account (e.g. outbound payment), while credits signify money coming in (e.g. manual top-up).</summary>
    /// <seealso cref="PaymentAccountTransactionsListDirection"/>
    public string? Direction { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    /// <summary>The beginning of query period</summary>
    public string? ValueDateFrom { get; set; }

    /// <summary>The end of query period</summary>
    public string? ValueDateTo { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("after", After)
            .Add("before", Before)
            .Add("direction", Direction)
            .Add("limit", Limit)
            .Add("value_date_from", ValueDateFrom)
            .Add("value_date_to", ValueDateTo)
            .Values;
}
