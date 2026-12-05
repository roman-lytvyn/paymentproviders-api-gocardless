using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>Blocks.ListAsync</c>.</summary>
public class BlocksListOptions
{
    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>Type of entity we will seek to match against when blocking the mandate. This can currently be one of 'email', 'email_domain', 'bank_account', or 'bank_name'.</summary>
    public string? BlockType { get; set; }

    /// <summary>Limit to records created within certain times.</summary>
    public IDictionary<string, string>? CreatedAt { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    /// <summary>The reason you wish to block this payer, can currently be one of 'identity_fraud', 'no_intent_to_pay', 'unfair_chargeback'. If the reason isn't captured by one of the above then 'other' can be selected but you must provide a reason description.</summary>
    public string? ReasonType { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("after", After)
            .Add("before", Before)
            .Add("block_type", BlockType)
            .AddDeep("created_at", CreatedAt)
            .Add("limit", Limit)
            .Add("reason_type", ReasonType)
            .Values;
}
