using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single mandate pdf.</summary>
public class MandatePdfResponse
{
    /// <summary>The mandate pdf from the response.</summary>
    [JsonProperty("mandate_pdfs")]
    public MandatePdf? MandatePdfs { get; set; }
}
