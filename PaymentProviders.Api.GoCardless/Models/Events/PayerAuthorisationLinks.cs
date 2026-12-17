using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a payer authorisation link resource.</summary>
public class PayerAuthorisationLinks
{
    /// <summary>Unique identifier, beginning with "BA".</summary>
    [JsonProperty("bank_account")]
    public string? BankAccount { get; set; }

    /// <summary>Unique identifier, beginning with "CU".</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }

    /// <summary>Unique identifier, beginning with "MD". Note that this prefix may not apply to mandates created before 2016.</summary>
    [JsonProperty("mandate")]
    public string? Mandate { get; set; }
}
