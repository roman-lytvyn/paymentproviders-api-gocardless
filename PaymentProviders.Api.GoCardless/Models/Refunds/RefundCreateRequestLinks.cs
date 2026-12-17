using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class RefundCreateRequestLinks
{
    /// <summary>ID of the mandate against which the refund is being made. Restricted: You must request access to Mandate Refunds by contacting our support team.</summary>
    [JsonProperty("mandate")]
    public string? Mandate { get; set; }

    /// <summary>ID of the payment against which the refund is being made.</summary>
    [JsonProperty("payment")]
    public string? Payment { get; set; }
}
