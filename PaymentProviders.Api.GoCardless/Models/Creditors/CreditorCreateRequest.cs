using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Creates a new creditor.</summary>
public class CreditorCreateRequest
{
    /// <summary>Prefix for the bank reference of payouts sent to this creditor. For instance, if the creditor's <c>bank_reference_prefix</c> was <c>ACME</c>, the bank reference of a payout sent to that creditor could be <c>ACME-8G7Q8</c>.</summary>
    [JsonProperty("bank_reference_prefix")]
    public string? BankReferencePrefix { get; set; }

    /// <summary>ISO 3166-1 alpha-2 code.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The type of business of the creditor. Currently, <c>individual</c>, <c>company</c>, <c>charity</c>, <c>partnership</c>, and <c>trust</c> are supported.</summary>
    /// <seealso cref="CreditorCreateRequestCreditorType"/>
    [JsonProperty("creditor_type")]
    public string? CreditorType { get; set; }

    /// <summary>Linked resources.</summary>
    [JsonProperty("links")]
    public Dictionary<string, object>? Links { get; set; }

    /// <summary>The creditor's trading name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
