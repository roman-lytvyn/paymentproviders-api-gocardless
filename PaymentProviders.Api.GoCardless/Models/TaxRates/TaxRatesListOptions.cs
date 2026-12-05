using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>TaxRates.ListAsync</c>.</summary>
public class TaxRatesListOptions
{
    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>The jurisdiction this tax rate applies to</summary>
    public string? Jurisdiction { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("after", After)
            .Add("before", Before)
            .Add("jurisdiction", Jurisdiction)
            .Add("limit", Limit)
            .Values;
}
