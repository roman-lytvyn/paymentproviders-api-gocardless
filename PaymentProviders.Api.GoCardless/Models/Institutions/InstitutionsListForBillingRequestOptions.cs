using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>Institutions.ListForBillingRequestAsync</c>.</summary>
public class InstitutionsListForBillingRequestOptions
{
    /// <summary>ISO 3166-1 alpha-2 code. The country code of the institution. If nothing is provided, institutions with the country code 'GB' are returned by default.</summary>
    public string? CountryCode { get; set; }

    /// <summary>ID(s) of the institution(s) to retrieve. More than one ID can be specified using a comma-separated string.</summary>
    public IEnumerable<string>? Ids { get; set; }

    /// <summary>Indicates whether to include temporarily disabled institutions in the response. If not provided or set to false, only enabled institutions will be returned.</summary>
    public string? IncludeDisabled { get; set; }

    /// <summary>A search substring for retrieving institution(s), based on the institution's name.</summary>
    public string? Search { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("country_code", CountryCode)
            .AddJoined("ids", Ids)
            .Add("include_disabled", IncludeDisabled)
            .Add("search", Search)
            .Values;
}
