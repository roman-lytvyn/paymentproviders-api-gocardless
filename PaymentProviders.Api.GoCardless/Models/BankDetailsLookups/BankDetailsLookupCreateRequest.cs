using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Performs a bank details lookup. As part of the lookup, a modulus check and reachability check are performed.</summary>
public class BankDetailsLookupCreateRequest
{
    /// <summary>The account holder name associated with the account number (if available). If provided for a UK or Eurozone bank account, Payer Name Verification is performed.</summary>
    [JsonProperty("account_holder_name")]
    public string? AccountHolderName { get; set; }

    /// <summary>Bank account number - see local details for more information. Alternatively you can provide an <c>iban</c>.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Bank code - see local details for more information. Alternatively you can provide an <c>iban</c>.</summary>
    [JsonProperty("bank_code")]
    public string? BankCode { get; set; }

    /// <summary>Branch code - see local details for more information. Alternatively you can provide an <c>iban</c>.</summary>
    [JsonProperty("branch_code")]
    public string? BranchCode { get; set; }

    /// <summary>ISO 3166-1 alpha-2 code. Must be provided if specifying local details.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>International Bank Account Number. Alternatively you can provide local details.</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }
}
