using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>NegativeBalanceLimits.ListAsync</c>.</summary>
public class NegativeBalanceLimitsListOptions
{
    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>Unique identifier, beginning with "CR".</summary>
    public string? Creditor { get; set; }

    /// <summary>ISO 4217 currency code. Currently "AUD", "CAD", "DKK", "EUR", "GBP", "NZD", "SEK" and "USD" are supported.</summary>
    /// <seealso cref="NegativeBalanceLimitsListCurrency"/>
    public string? Currency { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("after", After)
            .Add("before", Before)
            .Add("creditor", Creditor)
            .Add("currency", Currency)
            .Add("limit", Limit)
            .Values;
}
