using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Linked resources.</summary>
public class MandatePdfCreateRequestLinks
{
    /// <summary>ID of an existing creditor. Only required if your account manages multiple creditors.</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }

    /// <summary>ID of an existing mandate to build the PDF from. The customer's bank details will be censored in the generated PDF. No other parameters may be provided alongside this.</summary>
    [JsonProperty("mandate")]
    public string? Mandate { get; set; }
}
