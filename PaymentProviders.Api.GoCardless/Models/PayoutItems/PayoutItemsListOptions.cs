using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>PayoutItems.ListAsync</c>.</summary>
public class PayoutItemsListOptions
{
    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>Boolean value indicating whether the API should return tax data for the cutover period of April to August 2020. Defaults to false.</summary>
    /// <seealso cref="PayoutItemsListInclude2020TaxCutover"/>
    public string? Include2020TaxCutover { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    /// <summary>Unique identifier, beginning with "PO".</summary>
    public string? Payout { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("after", After)
            .Add("before", Before)
            .Add("include_2020_tax_cutover", Include2020TaxCutover)
            .Add("limit", Limit)
            .Add("payout", Payout)
            .Values;
}
