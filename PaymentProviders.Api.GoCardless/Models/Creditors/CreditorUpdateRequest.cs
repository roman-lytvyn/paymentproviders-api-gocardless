using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Updates a creditor object. Supports all of the fields supported when creating a creditor.</summary>
public class CreditorUpdateRequest
{
    /// <summary>The first line of the creditor's address.</summary>
    [JsonProperty("address_line1")]
    public string? AddressLine1 { get; set; }

    /// <summary>The second line of the creditor's address.</summary>
    [JsonProperty("address_line2")]
    public string? AddressLine2 { get; set; }

    /// <summary>The third line of the creditor's address.</summary>
    [JsonProperty("address_line3")]
    public string? AddressLine3 { get; set; }

    /// <summary>Prefix for the bank reference of payouts sent to this creditor. For instance, if the creditor's <c>bank_reference_prefix</c> was <c>ACME</c>, the bank reference of a payout sent to that creditor could be <c>ACME-8G7Q8</c>.</summary>
    [JsonProperty("bank_reference_prefix")]
    public string? BankReferencePrefix { get; set; }

    /// <summary>The city of the creditor's address.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>ISO 3166-1 alpha-2 code.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Linked resources.</summary>
    [JsonProperty("links")]
    public CreditorUpdateRequestLinks? Links { get; set; }

    /// <summary>The creditor's trading name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The creditor's postal code.</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    /// <summary>The creditor's address region, county or department.</summary>
    [JsonProperty("region")]
    public string? Region { get; set; }
}
