using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class BillingRequestWithActionCreateWithActionsRequestLinks
{
    /// <summary>ID of the associated creditor. Only required if your account manages multiple creditors.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }

    /// <summary>ID of the customer against which this request should be made.</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }

    /// <summary>(Optional) ID of the customer_bank_account against which this request should be made.</summary>
    [JsonProperty("customer_bank_account")]
    public string? CustomerBankAccount { get; set; }
}
