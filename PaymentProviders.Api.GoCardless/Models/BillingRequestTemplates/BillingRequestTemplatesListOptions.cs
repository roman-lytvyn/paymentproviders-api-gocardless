using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>BillingRequestTemplates.ListAsync</c>.</summary>
public class BillingRequestTemplatesListOptions
{
    /// <summary>Cursor pointing to the start of the desired set.</summary>
    public string? After { get; set; }

    /// <summary>Cursor pointing to the end of the desired set.</summary>
    public string? Before { get; set; }

    /// <summary>Number of records to return.</summary>
    public long? Limit { get; set; }

    /// <summary>(Optional) A scheme used for Open Banking payments. Currently <c>faster_payments</c> is supported in the UK (GBP) and <c>sepa_credit_transfer</c> and <c>sepa_instant_credit_transfer</c> are supported in supported Eurozone countries (EUR). For Eurozone countries, <c>sepa_credit_transfer</c> is used as the default. Please be aware that <c>sepa_instant_credit_transfer</c> may incur an additional fee for your customer.</summary>
    public string? PaymentRequestScheme { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("after", After)
            .Add("before", Before)
            .Add("limit", Limit)
            .Add("payment_request_scheme", PaymentRequestScheme)
            .Values;
}
