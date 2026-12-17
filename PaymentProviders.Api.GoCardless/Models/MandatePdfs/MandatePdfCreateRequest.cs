using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Generates a PDF mandate and returns its temporary URL.</summary>
public class MandatePdfCreateRequest
{
    /// <summary>Name of the account holder, as known by the bank. Usually this matches the name of the customer. This field cannot exceed 18 characters.</summary>
    [JsonProperty("account_holder_name")]
    public string? AccountHolderName { get; set; }

    /// <summary>Bank account number - see local details for more information. Alternatively you can provide an <c>iban</c>.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Bank account type. Required for USD-denominated bank accounts. Must not be provided for bank accounts in other currencies. See local details for more information.</summary>
    /// <seealso cref="MandatePdfCreateRequestAccountType"/>
    [JsonProperty("account_type")]
    public string? AccountType { get; set; }

    /// <summary>The first line of the customer's address.</summary>
    [JsonProperty("address_line1")]
    public string? AddressLine1 { get; set; }

    /// <summary>The second line of the customer's address.</summary>
    [JsonProperty("address_line2")]
    public string? AddressLine2 { get; set; }

    /// <summary>The third line of the customer's address.</summary>
    [JsonProperty("address_line3")]
    public string? AddressLine3 { get; set; }

    /// <summary>Bank code - see local details for more information. Alternatively you can provide an <c>iban</c>.</summary>
    [JsonProperty("bank_code")]
    public string? BankCode { get; set; }

    /// <summary>SWIFT BIC. Will be derived automatically if a valid <c>iban</c> or local details are provided.</summary>
    [JsonProperty("bic")]
    public string? Bic { get; set; }

    /// <summary>Branch code - see local details for more information. Alternatively you can provide an <c>iban</c>.</summary>
    [JsonProperty("branch_code")]
    public string? BranchCode { get; set; }

    /// <summary>The city of the customer's address.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>The customer's company name. Used to populate the "Customer Name or Company name" field on the PDF.</summary>
    [JsonProperty("company_name")]
    public string? CompanyName { get; set; }

    /// <summary>ISO 3166-1 alpha-2 code. Required if providing local details.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>For Danish customers only. The civic/company number (CPR or CVR) of the customer. Should only be supplied for Betalingsservice mandates.</summary>
    [JsonProperty("danish_identity_number")]
    public string? DanishIdentityNumber { get; set; }

    /// <summary>The customer's family name (i.e. last name). Used to populate the "Customer Name or Company name" field on the PDF. Ignored if <c>company_name</c> is provided.</summary>
    [JsonProperty("family_name")]
    public string? FamilyName { get; set; }

    /// <summary>The customer's given name (i.e. first name). Used to populate the "Customer Name or Company name" field on the PDF. Ignored if <c>company_name</c> is provided.</summary>
    [JsonProperty("given_name")]
    public string? GivenName { get; set; }

    /// <summary>International Bank Account Number. Alternatively you can provide local details. IBANs cannot be provided for Autogiro mandates.</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }

    /// <summary>Linked resources.</summary>
    [JsonProperty("links")]
    public MandatePdfCreateRequestLinks? Links { get; set; }

    /// <summary>Unique 6 to 18 character reference. This may be left blank at the point of signing.</summary>
    [JsonProperty("mandate_reference")]
    public string? MandateReference { get; set; }

    /// <summary>For American customers only. IP address of the computer used by the customer to set up the mandate. This is required in order to create compliant Mandate PDFs according to the ACH scheme rules.</summary>
    [JsonProperty("payer_ip_address")]
    public string? PayerIpAddress { get; set; }

    /// <summary>The customer phone number. Should only be provided for BECS NZ mandates.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>The customer's postal code.</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    /// <summary>The customer's address region, county or department. For US customers a 2 letter ISO3166-2:US state code is required (e.g. <c>CA</c> for California).</summary>
    [JsonProperty("region")]
    public string? Region { get; set; }

    /// <summary>Direct Debit scheme. Can be supplied or automatically detected from the bank account details provided. If you do not provide a scheme, you must provide either a mandate, an <c>iban</c>, or local details including a <c>country_code</c>.</summary>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }

    /// <summary>If provided, a form will be generated with this date and no signature field.</summary>
    [JsonProperty("signature_date")]
    public string? SignatureDate { get; set; }

    /// <summary>For American customers only. Subscription amount being authorised by the mandate. In the lowest denomination for the currency (cents in USD). Is required if <c>subscription_frequency</c> has been provided.</summary>
    [JsonProperty("subscription_amount")]
    public long? SubscriptionAmount { get; set; }

    /// <summary>For American customers only. Frequency of the subscription being authorised by the mandate. One of <c>weekly</c>, <c>monthly</c> or <c>yearly</c>. Is required if <c>subscription_amount</c> has been provided.</summary>
    [JsonProperty("subscription_frequency")]
    public string? SubscriptionFrequency { get; set; }

    /// <summary>For Swedish customers only. The civic/company number (personnummer, samordningsnummer, or organisationsnummer) of the customer. Should only be supplied for Autogiro mandates.</summary>
    [JsonProperty("swedish_identity_number")]
    public string? SwedishIdentityNumber { get; set; }
}
