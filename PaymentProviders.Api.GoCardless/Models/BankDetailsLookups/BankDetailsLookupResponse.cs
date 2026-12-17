using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single bank details lookup.</summary>
public class BankDetailsLookupResponse
{
    /// <summary>The bank details lookup from the response.</summary>
    [JsonProperty("bank_details_lookups")]
    public BankDetailsLookup? BankDetailsLookups { get; set; }
}
