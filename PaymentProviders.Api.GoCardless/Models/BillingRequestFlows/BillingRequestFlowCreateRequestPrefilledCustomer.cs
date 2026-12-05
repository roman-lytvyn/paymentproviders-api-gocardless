using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Customer information used to prefill the payment page so your customer doesn't have to re-type details you already hold about them. It will be stored unvalidated and the customer will be able to review and amend it before completing the form.</summary>
public class BillingRequestFlowCreateRequestPrefilledCustomer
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

    /// <summary>Customer's company name. Company name should only be provided if <c>given_name</c> and <c>family_name</c> are null.</summary>
    [JsonProperty("company_name")]
    public string? CompanyName { get; set; }

    /// <summary>ISO 3166-1 alpha-2 code.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>For Danish customers only. The civic/company number (CPR or CVR) of the customer.</summary>
    [JsonProperty("danish_identity_number")]
    public string? DanishIdentityNumber { get; set; }

    /// <summary>Customer's email address.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Customer's surname.</summary>
    [JsonProperty("family_name")]
    public string? FamilyName { get; set; }

    /// <summary>Customer's first name.</summary>
    [JsonProperty("given_name")]
    public string? GivenName { get; set; }

    /// <summary>ISO 639-1 code. Used as the language for the payment page.</summary>
    [JsonProperty("language")]
    public string? Language { get; set; }

    /// <summary>The customer's phone number.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>The customer's postal code.</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    /// <summary>The customer's address region, county or department.</summary>
    [JsonProperty("region")]
    public string? Region { get; set; }

    /// <summary>For Swedish customers only. The civic/company number (personnummer, samordningsnummer, or organisationsnummer) of the customer.</summary>
    [JsonProperty("swedish_identity_number")]
    public string? SwedishIdentityNumber { get; set; }
}
