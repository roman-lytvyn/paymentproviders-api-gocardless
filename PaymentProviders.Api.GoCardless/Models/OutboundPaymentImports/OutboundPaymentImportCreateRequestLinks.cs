using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class OutboundPaymentImportCreateRequestLinks
{
    /// <summary>ID of the creditor who sends the outbound payments from the import.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }
}
