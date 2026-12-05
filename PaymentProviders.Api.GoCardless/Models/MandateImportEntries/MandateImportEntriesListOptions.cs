using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>MandateImportEntries.ListAsync</c>.</summary>
public class MandateImportEntriesListOptions
{
    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    /// <summary>Unique identifier, beginning with "IM".</summary>
    public string? MandateImport { get; set; }

    /// <summary>One of:</summary>
    /// <seealso cref="MandateImportEntriesListStatus"/>
    public string? Status { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("after", After)
            .Add("before", Before)
            .Add("limit", Limit)
            .Add("mandate_import", MandateImport)
            .Add("status", Status)
            .Values;
}
