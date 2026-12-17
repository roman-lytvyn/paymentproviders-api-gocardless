using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class PayerThemeCreateForCreditorRequestLinks
{
    /// <summary>ID of the creditor the payer theme belongs to</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }
}
