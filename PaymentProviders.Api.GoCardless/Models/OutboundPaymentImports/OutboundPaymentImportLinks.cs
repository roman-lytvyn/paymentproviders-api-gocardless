using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this OutboundPaymentImport</summary>
public class OutboundPaymentImportLinks
{
    /// <summary>ID of the creditor who sends the outbound payments from the import.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }
}
