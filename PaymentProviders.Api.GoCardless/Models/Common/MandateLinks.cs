using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this Mandate</summary>
public class MandateLinks
{
    /// <summary>ID of the associated creditor.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }

    /// <summary>ID of the associated customer</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }

    /// <summary>ID of the associated customer bank account which the mandate is created and submits payments against.</summary>
    [JsonProperty("customer_bank_account")]
    public string? CustomerBankAccount { get; set; }

    /// <summary>ID of the new mandate if this mandate has been replaced.</summary>
    [JsonProperty("new_mandate")]
    public string? NewMandate { get; set; }
}
