using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request with action billing requests resources customer resource.</summary>
public class BillingRequestWithActionBillingRequestsResourcesCustomer
{
    /// <summary>Customer's company name. Required unless a <c>given_name</c> and <c>family_name</c> are provided. For Canadian customers, the use of a <c>company_name</c> value will mean that any mandate created from this customer will be considered to be a "Business PAD" (otherwise, any mandate will be considered to be a "Personal PAD").</summary>
    [JsonProperty("company_name")]
    public string? CompanyName { get; set; }

    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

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
}
