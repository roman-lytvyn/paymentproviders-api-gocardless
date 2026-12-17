using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single transferred mandate.</summary>
public class TransferredMandateResponse
{
    /// <summary>The transferred mandate from the response.</summary>
    [JsonProperty("transferred_mandates")]
    public TransferredMandate? TransferredMandates { get; set; }
}
