using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request with action billing requests resources customer billing detail resource.</summary>
public class BillingRequestWithActionBillingRequestsResourcesCustomerBillingDetail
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

    /// <summary>ISO 3166-1 alpha-2 code.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>For Danish customers only. The civic/company number (CPR or CVR) of the customer. Must be supplied if the customer's bank account is denominated in Danish krone (DKK).</summary>
    [JsonProperty("danish_identity_number")]
    public string? DanishIdentityNumber { get; set; }

    /// <summary>Unique identifier, beginning with "CU".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>For ACH customers only. Required for ACH customers. A string containing the IP address of the payer to whom the mandate belongs (i.e. as a result of their completion of a mandate setup flow in their browser).</summary>
    [JsonProperty("ip_address")]
    public string? IpAddress { get; set; }

    /// <summary>The customer's postal code.</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    /// <summary>The customer's address region, county or department. For US customers a 2 letter ISO3166-2:US state code is required (e.g. <c>CA</c> for California).</summary>
    [JsonProperty("region")]
    public string? Region { get; set; }

    /// <summary>The schemes associated with this customer billing detail</summary>
    [JsonProperty("schemes")]
    public List<string>? Schemes { get; set; }

    /// <summary>For Swedish customers only. The civic/company number (personnummer, samordningsnummer, or organisationsnummer) of the customer. Must be supplied if the customer's bank account is denominated in Swedish krona (SEK). This field cannot be changed once it has been set.</summary>
    [JsonProperty("swedish_identity_number")]
    public string? SwedishIdentityNumber { get; set; }
}
