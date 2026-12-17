using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a creditor scheme identifier resource.</summary>
public class CreditorSchemeIdentifier
{
    /// <summary>The first line of the scheme identifier's support address.</summary>
    [JsonProperty("address_line1")]
    public string? AddressLine1 { get; set; }

    /// <summary>The second line of the scheme identifier's support address.</summary>
    [JsonProperty("address_line2")]
    public string? AddressLine2 { get; set; }

    /// <summary>The third line of the scheme identifier's support address.</summary>
    [JsonProperty("address_line3")]
    public string? AddressLine3 { get; set; }

    /// <summary>Whether a custom reference can be submitted for mandates using this scheme identifier.</summary>
    [JsonProperty("can_specify_mandate_reference")]
    public bool? CanSpecifyMandateReference { get; set; }

    /// <summary>The city of the scheme identifier's support address.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>ISO 3166-1 alpha-2 code.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The currency of the scheme identifier.</summary>
    /// <seealso cref="CreditorSchemeIdentifierCurrency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Scheme identifier's support email address.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Unique identifier, usually beginning with "SU".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The minimum interval, in working days, between the sending of a pre-notification to the customer, and the charge date of a payment using this scheme identifier.</summary>
    [JsonProperty("minimum_advance_notice")]
    public long? MinimumAdvanceNotice { get; set; }

    /// <summary>The name which appears on customers' bank statements. This should usually be the merchant's trading name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Scheme identifier's support phone number.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>The scheme identifier's support postal code.</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    /// <summary>The scheme-unique identifier against which payments are submitted.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>The scheme identifier's support address region, county or department.</summary>
    [JsonProperty("region")]
    public string? Region { get; set; }

    /// <summary>The scheme which this scheme identifier applies to.</summary>
    /// <seealso cref="CreditorSchemeIdentifierScheme"/>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }

    /// <summary>The status of the scheme identifier. Only <c>active</c> scheme identifiers will be applied to a creditor and used against payments.</summary>
    /// <seealso cref="CreditorSchemeIdentifierStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
