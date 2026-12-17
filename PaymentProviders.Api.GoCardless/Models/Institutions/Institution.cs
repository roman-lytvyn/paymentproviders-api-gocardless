using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a institution resource.</summary>
public class Institution
{
    /// <summary>ISO 3166-1 alpha-2 code. The country code of the institution. If nothing is provided, institutions with the country code 'GB' are returned by default.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>A URL pointing to the icon for this institution</summary>
    [JsonProperty("icon_url")]
    public string? IconUrl { get; set; }

    /// <summary>The unique identifier for this institution</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Defines individual limits for business and personal accounts.</summary>
    [JsonProperty("limits")]
    public InstitutionLimits? Limits { get; set; }

    /// <summary>A URL pointing to the logo for this institution</summary>
    [JsonProperty("logo_url")]
    public string? LogoUrl { get; set; }

    /// <summary>A human readable name for this institution</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The roles assigned to this institution, representing the open banking features it supports.</summary>
    [JsonProperty("roles")]
    public List<string>? Roles { get; set; }

    /// <summary>The status of the institution</summary>
    /// <seealso cref="InstitutionStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
