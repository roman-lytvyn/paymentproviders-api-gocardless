using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a creditor bank account resource.</summary>
public class CreditorBankAccount
{
    /// <summary>Name of the account holder, as known by the bank. Usually this is the same as the name stored with the linked creditor. This field will be transliterated, upcased and truncated to 18 characters.</summary>
    [JsonProperty("account_holder_name")]
    public string? AccountHolderName { get; set; }

    /// <summary>The last few digits of the account number. Currently 4 digits for NZD bank accounts and 2 digits for other currencies.</summary>
    [JsonProperty("account_number_ending")]
    public string? AccountNumberEnding { get; set; }

    /// <summary>Bank account type. Required for USD-denominated bank accounts. Must not be provided for bank accounts in other currencies. See local details for more information.</summary>
    /// <seealso cref="CreditorBankAccountAccountType"/>
    [JsonProperty("account_type")]
    public string? AccountType { get; set; }

    /// <summary>Name of bank, taken from the bank details.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>ISO 3166-1 alpha-2 code. Defaults to the country code of the <c>iban</c> if supplied, otherwise is required.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>ISO 4217 currency code. Currently "AUD", "CAD", "DKK", "EUR", "GBP", "NZD", "SEK" and "USD" are supported.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Boolean value showing whether the bank account is enabled or disabled.</summary>
    [JsonProperty("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>Unique identifier, beginning with "BA".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Resources linked to this CreditorBankAccount.</summary>
    [JsonProperty("links")]
    public CreditorBankAccountLinks? Links { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Verification status of the Bank Account. Can be one of <c>pending</c>, <c>in_review</c> or <c>successful</c></summary>
    /// <seealso cref="CreditorBankAccountVerificationStatus"/>
    [JsonProperty("verification_status")]
    public string? VerificationStatus { get; set; }
}
