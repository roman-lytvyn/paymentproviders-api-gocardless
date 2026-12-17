using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this VerificationDetail</summary>
public class VerificationDetailLinks
{
    /// <summary>ID of the creditor</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }
}
