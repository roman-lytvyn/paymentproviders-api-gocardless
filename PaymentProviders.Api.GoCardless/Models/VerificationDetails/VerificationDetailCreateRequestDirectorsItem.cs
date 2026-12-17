using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>A primary director of the company represented by the creditor.</summary>
public class VerificationDetailCreateRequestDirectorsItem
{
    /// <summary>The city of the person's address.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>ISO 3166-1 alpha-2 code.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The person's date of birth.</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }

    /// <summary>The person's family name.</summary>
    [JsonProperty("family_name")]
    public string? FamilyName { get; set; }

    /// <summary>The person's given name.</summary>
    [JsonProperty("given_name")]
    public string? GivenName { get; set; }

    /// <summary>The person's postal code.</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    /// <summary>The street of the person's address.</summary>
    [JsonProperty("street")]
    public string? Street { get; set; }
}
