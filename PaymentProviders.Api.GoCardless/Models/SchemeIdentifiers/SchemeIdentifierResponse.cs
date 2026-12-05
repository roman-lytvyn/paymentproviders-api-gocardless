using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single scheme identifier.</summary>
public class SchemeIdentifierResponse
{
    /// <summary>The scheme identifier from the response.</summary>
    [JsonProperty("scheme_identifiers")]
    public SchemeIdentifier? SchemeIdentifiers { get; set; }
}
