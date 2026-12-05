using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>Institutions.ListAsync</c>.</summary>
public class InstitutionsListOptions
{
    /// <summary>(Currently only supports UK sort-codes) The six-digit number that identifies both the bank and the specific branch where an account is held, eg. '601234'.</summary>
    public string? BranchCode { get; set; }

    /// <summary>ISO 3166-1 alpha-2 code. The country code of the institution. If nothing is provided, institutions with the country code 'GB' are returned by default.</summary>
    public string? CountryCode { get; set; }

    /// <summary>The feature that institutions support. The available options include <c>pis</c>, <c>vrp_sweeping</c>, and <c>vrp_commercial</c>. If nothing is provided, institutions supporting 'pis' are returned by default.</summary>
    public string? Feature { get; set; }

    /// <summary>Indicates whether to include temporarily disabled institutions in the response. If not provided or set to false, only enabled institutions will be returned.</summary>
    public string? IncludeDisabled { get; set; }

    /// <summary>The scheme that institutions support. The available options include <c>faster_payments</c>, <c>sepa_credit_transfer</c>, and <c>sepa_instant_credit_transfer</c>. If nothing is provided, no scheme filter is applied to the returned institutions.</summary>
    public string? Scheme { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("branch_code", BranchCode)
            .Add("country_code", CountryCode)
            .Add("feature", Feature)
            .Add("include_disabled", IncludeDisabled)
            .Add("scheme", Scheme)
            .Values;
}
