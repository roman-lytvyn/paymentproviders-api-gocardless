using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>Customers.ListAsync</c>.</summary>
public class CustomersListOptions
{
    /// <summary>Boolean indicating whether the customer has any actions required.</summary>
    /// <seealso cref="CustomersListActionRequired"/>
    public string? ActionRequired { get; set; }

    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>Limit to records created within certain times.</summary>
    public IDictionary<string, string>? CreatedAt { get; set; }

    /// <summary>ISO 4217 currency code. Currently "AUD", "CAD", "DKK", "EUR", "GBP", "NZD", "SEK" and "USD" are supported.</summary>
    /// <seealso cref="CustomersListCurrency"/>
    public string? Currency { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    /// <summary>The direction to sort in. One of:</summary>
    /// <seealso cref="CustomersListSortDirection"/>
    public string? SortDirection { get; set; }

    /// <summary>Field by which to sort records. One of:</summary>
    /// <seealso cref="CustomersListSortField"/>
    public string? SortField { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("action_required", ActionRequired)
            .Add("after", After)
            .Add("before", Before)
            .AddDeep("created_at", CreatedAt)
            .Add("currency", Currency)
            .Add("limit", Limit)
            .Add("sort_direction", SortDirection)
            .Add("sort_field", SortField)
            .Values;
}
