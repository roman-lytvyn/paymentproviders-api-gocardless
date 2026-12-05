using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a list of scheme identifiers.</summary>
public class SchemeIdentifierListResponse
{
    /// <summary>The list of scheme identifiers from the response.</summary>
    [JsonProperty("scheme_identifiers")]
    public List<SchemeIdentifier>? SchemeIdentifiers { get; set; }

    /// <summary>Response metadata (e.g. pagination cursors)</summary>
    [JsonProperty("meta")]
    public Meta? Meta { get; set; }
}
