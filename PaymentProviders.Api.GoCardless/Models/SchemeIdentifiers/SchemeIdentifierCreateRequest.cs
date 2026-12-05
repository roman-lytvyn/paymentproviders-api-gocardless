using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Creates a new scheme identifier. The scheme identifier status will be <c>pending</c> while GoCardless is processing the request. Once the scheme identifier is ready to be used the status will be updated to <c>active</c>. At this point, GoCardless will emit a scheme identifier activated event via webhook to notify you of this change. In Bacs, it will take up to five working days for a scheme identifier to become active. On other schemes, including SEPA, this happens instantly.</summary>
public class SchemeIdentifierCreateRequest
{
    /// <summary>Linked resources.</summary>
    [JsonProperty("links")]
    public SchemeIdentifierCreateRequestLinks? Links { get; set; }

    /// <summary>The name which appears on customers' bank statements. This should usually be the merchant's trading name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The scheme which this scheme identifier applies to.</summary>
    /// <seealso cref="SchemeIdentifierCreateRequestScheme"/>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }
}
