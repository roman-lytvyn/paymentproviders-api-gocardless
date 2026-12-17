using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class OutboundPaymentWithdrawRequestLinks
{
    /// <summary>ID of the creditor who sends the outbound payment.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }
}
