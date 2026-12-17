using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>If the billing request has a pending <c>collect_bank_account</c> action, this endpoint can be used to collect the details in order to complete it.</summary>
public class BillingRequestCollectBankAccountRequest
{
    /// <summary>Name of the account holder, as known by the bank. The full name provided when the customer is created is stored and is available via the API, but is transliterated, upcased, and truncated to 18 characters in bank submissions. This field is required unless the request includes a customer bank account token.</summary>
    [JsonProperty("account_holder_name")]
    public string? AccountHolderName { get; set; }

    /// <summary>Bank account number - see local details for more information. Alternatively you can provide an <c>iban</c>.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Account number suffix (only for bank accounts denominated in NZD) - see local details for more information.</summary>
    [JsonProperty("account_number_suffix")]
    public string? AccountNumberSuffix { get; set; }

    /// <summary>Bank account type. Required for USD-denominated bank accounts. Must not be provided for bank accounts in other currencies. See local details for more information.</summary>
    /// <seealso cref="BillingRequestCollectBankAccountRequestAccountType"/>
    [JsonProperty("account_type")]
    public string? AccountType { get; set; }

    /// <summary>Bank code - see local details for more information. Alternatively you can provide an <c>iban</c>.</summary>
    [JsonProperty("bank_code")]
    public string? BankCode { get; set; }

    /// <summary>Branch code - see local details for more information. Alternatively you can provide an <c>iban</c>.</summary>
    [JsonProperty("branch_code")]
    public string? BranchCode { get; set; }

    /// <summary>ISO 3166-1 alpha-2 code. Defaults to the country code of the <c>iban</c> if supplied, otherwise is required.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>ISO 4217 currency code. Currently "AUD", "CAD", "DKK", "EUR", "GBP", "NZD", "SEK" and "USD" are supported.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>International Bank Account Number. Alternatively you can provide local details. IBANs are not accepted for Swedish bank accounts denominated in SEK - you must supply local details.</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>A unique record such as an email address, mobile number or company number, that can be used to make and accept payments.</summary>
    [JsonProperty("pay_id")]
    public string? PayId { get; set; }
}
