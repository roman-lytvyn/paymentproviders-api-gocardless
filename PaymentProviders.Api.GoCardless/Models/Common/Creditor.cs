using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a creditor resource.</summary>
public class Creditor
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

    /// <summary>Boolean indicating whether the creditor is permitted to create refunds.</summary>
    [JsonProperty("can_create_refunds")]
    public bool? CanCreateRefunds { get; set; }

    /// <summary>The city of the creditor's address.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>ISO 3166-1 alpha-2 code.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The type of business of the creditor. Currently, <c>individual</c>, <c>company</c>, <c>charity</c>, <c>partnership</c>, and <c>trust</c> are supported.</summary>
    /// <seealso cref="CreditorCreditorType"/>
    [JsonProperty("creditor_type")]
    public string? CreditorType { get; set; }

    /// <summary>Boolean value indicating whether creditor has the Custom Payment Pages functionality enabled.</summary>
    [JsonProperty("custom_payment_pages_enabled")]
    public bool? CustomPaymentPagesEnabled { get; set; }

    /// <summary>ISO 4217 code for the currency in which amounts will be paid out (after foreign exchange). Currently "AUD", "CAD", "DKK", "EUR", "GBP", "NZD", "SEK" and "USD" are supported. Present only if payouts will be (or were) made via foreign exchange.</summary>
    /// <seealso cref="CreditorFxPayoutCurrency"/>
    [JsonProperty("fx_payout_currency")]
    public string? FxPayoutCurrency { get; set; }

    /// <summary>Unique identifier, beginning with "CR".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Resources linked to this Creditor.</summary>
    [JsonProperty("links")]
    public CreditorLinks? Links { get; set; }

    /// <summary>URL for the creditor's logo, which may be shown on their payment pages.</summary>
    [JsonProperty("logo_url")]
    public string? LogoUrl { get; set; }

    /// <summary>Boolean value indicating whether creditor has the Mandate Imports functionality enabled.</summary>
    [JsonProperty("mandate_imports_enabled")]
    public bool? MandateImportsEnabled { get; set; }

    /// <summary>Boolean value indicating whether the organisation is responsible for sending all customer notifications (note this is separate from the functionality described here). If you are a partner app, and this value is true, you should not send notifications on behalf of this organisation.</summary>
    [JsonProperty("merchant_responsible_for_notifications")]
    public bool? MerchantResponsibleForNotifications { get; set; }

    /// <summary>The creditor's trading name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The creditor's postal code.</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    /// <summary>The creditor's address region, county or department.</summary>
    [JsonProperty("region")]
    public string? Region { get; set; }

    /// <summary>An array of the scheme identifiers this creditor can create mandates against.</summary>
    [JsonProperty("scheme_identifiers")]
    public List<CreditorSchemeIdentifier>? SchemeIdentifiers { get; set; }

    /// <summary>The creditor's verification status, indicating whether they can yet receive payouts. For more details on handling verification as a partner, see our "Helping your users get verified" guide. One of:</summary>
    /// <seealso cref="CreditorVerificationStatus"/>
    [JsonProperty("verification_status")]
    public string? VerificationStatus { get; set; }
}
