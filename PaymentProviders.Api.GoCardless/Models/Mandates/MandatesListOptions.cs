using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>Mandates.ListAsync</c>.</summary>
public class MandatesListOptions
{
    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>Limit to records created within certain times.</summary>
    public IDictionary<string, string>? CreatedAt { get; set; }

    /// <summary>ID of a creditor. If specified, this endpoint will return all mandates for the given creditor. Cannot be used in conjunction with <c>customer</c> or <c>customer_bank_account</c></summary>
    public string? Creditor { get; set; }

    /// <summary>ID of a customer. If specified, this endpoint will return all mandates for the given customer. Cannot be used in conjunction with <c>customer_bank_account</c> or <c>creditor</c></summary>
    public string? Customer { get; set; }

    /// <summary>ID of a customer bank account. If specified, this endpoint will return all mandates for the given bank account. Cannot be used in conjunction with <c>customer</c> or <c>creditor</c></summary>
    public string? CustomerBankAccount { get; set; }

    /// <summary>Includes linked resources in the response. Use <c>customer</c> to embed customer details, or <c>bank_account</c> to embed bank account details.</summary>
    public IEnumerable<string>? Include { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    /// <summary>Mandate type</summary>
    public string? MandateType { get; set; }

    /// <summary>Unique reference. Different schemes have different length and character set requirements. GoCardless will generate a unique reference satisfying the different scheme requirements if this field is left blank.</summary>
    public string? Reference { get; set; }

    /// <summary>Scheme you'd like to retrieve mandates for</summary>
    public IEnumerable<string>? Scheme { get; set; }

    /// <summary>One or more valid statuses</summary>
    /// <seealso cref="MandatesListStatus"/>
    public IEnumerable<string>? Status { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("after", After)
            .Add("before", Before)
            .AddDeep("created_at", CreatedAt)
            .Add("creditor", Creditor)
            .Add("customer", Customer)
            .Add("customer_bank_account", CustomerBankAccount)
            .AddJoined("include", Include)
            .Add("limit", Limit)
            .Add("mandate_type", MandateType)
            .Add("reference", Reference)
            .AddJoined("scheme", Scheme)
            .AddJoined("status", Status)
            .Values;
}
