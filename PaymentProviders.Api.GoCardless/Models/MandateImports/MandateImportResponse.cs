using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>An API response for a request returning a single mandate import.</summary>
public class MandateImportResponse
{
    /// <summary>The mandate import from the response.</summary>
    [JsonProperty("mandate_imports")]
    public MandateImport? MandateImports { get; set; }
}
