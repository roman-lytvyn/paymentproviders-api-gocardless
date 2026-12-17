using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this Refund</summary>
public class RefundLinks
{
    /// <summary>ID of the mandate against which the refund is being made.</summary>
    [JsonProperty("mandate")]
    public string? Mandate { get; set; }

    /// <summary>ID of the payment against which the refund is being made.</summary>
    [JsonProperty("payment")]
    public string? Payment { get; set; }
}
