using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single creditor.</summary>
public class CreditorResponse
{
    /// <summary>The creditor from the response.</summary>
    [JsonProperty("creditors")]
    public Creditor? Creditors { get; set; }
}
