using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Mandate imports are first created, before mandates are added one-at-a-time, so this endpoint merely signals the start of the import process. Once you've finished adding entries to an import, you should submit it.</summary>
public class MandateImportCreateRequest
{
    /// <summary>Linked resources.</summary>
    [JsonProperty("links")]
    public MandateImportCreateRequestLinks? Links { get; set; }

    /// <summary>A bank payment scheme. Currently "ach", "autogiro", "bacs", "becs", "becs_nz", "betalingsservice", "faster_payments", "pad", "pay_to" and "sepa_core" are supported.</summary>
    /// <seealso cref="MandateImportCreateRequestScheme"/>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }
}
