using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a mandate pdf resource.</summary>
public class MandatePdf
{
    /// <summary>The date and time at which the <c>url</c> will expire (10 minutes after the original request).</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>The URL at which this mandate PDF can be viewed until it expires at the date and time specified by <c>expires_at</c>. You should not store this URL or rely on its structure remaining the same.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}
