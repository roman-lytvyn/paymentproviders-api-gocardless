using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class MandateCreateRequestLinks
{
    /// <summary>ID of the associated creditor. Only required if your account manages multiple creditors.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }

    /// <summary>ID of the associated customer bank account which the mandate is created and submits payments against.</summary>
    [JsonProperty("customer_bank_account")]
    public string? CustomerBankAccount { get; set; }
}
