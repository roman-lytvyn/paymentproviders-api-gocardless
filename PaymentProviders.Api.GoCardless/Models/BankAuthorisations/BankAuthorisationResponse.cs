using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single bank authorisation.</summary>
public class BankAuthorisationResponse
{
    /// <summary>The bank authorisation from the response.</summary>
    [JsonProperty("bank_authorisations")]
    public BankAuthorisation? BankAuthorisations { get; set; }
}
