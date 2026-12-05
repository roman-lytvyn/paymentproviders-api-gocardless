using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this CustomerBankAccount</summary>
public class CustomerBankAccountLinks
{
    /// <summary>ID of the customer that owns this bank account.</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }
}
