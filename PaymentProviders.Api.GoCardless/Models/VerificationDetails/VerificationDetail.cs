using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a verification detail resource.</summary>
public class VerificationDetail
{
    /// <summary>The first line of the company's address.</summary>
    [JsonProperty("address_line1")]
    public string? AddressLine1 { get; set; }

    /// <summary>The second line of the company's address.</summary>
    [JsonProperty("address_line2")]
    public string? AddressLine2 { get; set; }

    /// <summary>The third line of the company's address.</summary>
    [JsonProperty("address_line3")]
    public string? AddressLine3 { get; set; }

    /// <summary>The city of the company's address.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>The company's registration number.</summary>
    [JsonProperty("company_number")]
    public string? CompanyNumber { get; set; }

    /// <summary>The country code of the company's address.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>A summary describing what the company does.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The company's directors.</summary>
    [JsonProperty("directors")]
    public List<VerificationDetailDirector>? Directors { get; set; }

    /// <summary>Resources linked to this VerificationDetail.</summary>
    [JsonProperty("links")]
    public VerificationDetailLinks? Links { get; set; }

    /// <summary>The company's legal name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The company's postal code.</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    /// <summary>The region of the company's address.</summary>
    [JsonProperty("region")]
    public string? Region { get; set; }
}
