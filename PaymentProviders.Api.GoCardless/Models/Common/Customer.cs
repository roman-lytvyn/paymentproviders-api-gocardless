using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a customer resource.</summary>
public class Customer
{
    /// <summary>The first line of the customer's address.</summary>
    [JsonProperty("address_line1")]
    public string? AddressLine1 { get; set; }

    /// <summary>The second line of the customer's address.</summary>
    [JsonProperty("address_line2")]
    public string? AddressLine2 { get; set; }

    /// <summary>The third line of the customer's address.</summary>
    [JsonProperty("address_line3")]
    public string? AddressLine3 { get; set; }

    /// <summary>The city of the customer's address.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>Customer's company name. Required unless a <c>given_name</c> and <c>family_name</c> are provided. For Canadian customers, the use of a <c>company_name</c> value will mean that any mandate created from this customer will be considered to be a "Business PAD" (otherwise, any mandate will be considered to be a "Personal PAD").</summary>
    [JsonProperty("company_name")]
    public string? CompanyName { get; set; }

    /// <summary>ISO 3166-1 alpha-2 code.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>For Danish customers only. The civic/company number (CPR or CVR) of the customer. Must be supplied if the customer's bank account is denominated in Danish krone (DKK).</summary>
    [JsonProperty("danish_identity_number")]
    public string? DanishIdentityNumber { get; set; }

    /// <summary>Customer's email address. Required in most cases, as this allows GoCardless to send notifications to this customer.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Customer's surname. Required unless a <c>company_name</c> is provided.</summary>
    [JsonProperty("family_name")]
    public string? FamilyName { get; set; }

    /// <summary>Customer's first name. Required unless a <c>company_name</c> is provided.</summary>
    [JsonProperty("given_name")]
    public string? GivenName { get; set; }

    /// <summary>Unique identifier, beginning with "CU".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>ISO 639-1 code. Used as the language for notification emails sent by GoCardless if your organisation does not send its own (see compliance requirements). Currently only "en", "fr", "de", "pt", "es", "it", "nl", "da", "nb", "sl", "sv" are supported. If this is not provided, the language will be chosen based on the <c>country_code</c> (if supplied) or default to "en".</summary>
    [JsonProperty("language")]
    public string? Language { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }

    /// <summary>ITU E.123 formatted phone number, including country code.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>The customer's postal code.</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    /// <summary>The customer's address region, county or department. For US customers a 2 letter ISO3166-2:US state code is required (e.g. <c>CA</c> for California).</summary>
    [JsonProperty("region")]
    public string? Region { get; set; }

    /// <summary>For Swedish customers only. The civic/company number (personnummer, samordningsnummer, or organisationsnummer) of the customer. Must be supplied if the customer's bank account is denominated in Swedish krona (SEK). This field cannot be changed once it has been set.</summary>
    [JsonProperty("swedish_identity_number")]
    public string? SwedishIdentityNumber { get; set; }
}
