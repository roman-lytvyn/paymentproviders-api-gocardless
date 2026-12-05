using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>CurrencyExchangeRates.ListAsync</c>.</summary>
public class CurrencyExchangeRatesListOptions
{
    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    /// <summary>Source currency</summary>
    public string? Source { get; set; }

    /// <summary>Target currency</summary>
    public string? Target { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("after", After)
            .Add("before", Before)
            .Add("limit", Limit)
            .Add("source", Source)
            .Add("target", Target)
            .Values;
}
