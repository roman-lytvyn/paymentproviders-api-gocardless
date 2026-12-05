using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Creates a new verification detail</summary>
public class VerificationDetailCreateRequest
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

    /// <summary>A summary describing what the company does.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The company's directors.</summary>
    [JsonProperty("directors")]
    public List<VerificationDetailCreateRequestDirectorsItem>? Directors { get; set; }

    /// <summary>Linked resources.</summary>
    [JsonProperty("links")]
    public VerificationDetailCreateRequestLinks? Links { get; set; }

    /// <summary>The company's legal name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The company's postal code.</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }
}
