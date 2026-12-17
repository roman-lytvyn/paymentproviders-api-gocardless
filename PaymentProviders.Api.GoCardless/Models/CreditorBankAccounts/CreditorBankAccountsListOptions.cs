using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>CreditorBankAccounts.ListAsync</c>.</summary>
public class CreditorBankAccountsListOptions
{
    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>Limit to records created within certain times.</summary>
    public IDictionary<string, string>? CreatedAt { get; set; }

    /// <summary>Unique identifier, beginning with "CR".</summary>
    public string? Creditor { get; set; }

    /// <summary>If <c>true</c>, only return enabled bank accounts. If <c>false</c>, only return disabled bank accounts.</summary>
    public bool? Enabled { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("after", After)
            .Add("before", Before)
            .AddDeep("created_at", CreatedAt)
            .Add("creditor", Creditor)
            .Add("enabled", Enabled)
            .Add("limit", Limit)
            .Values;
}
