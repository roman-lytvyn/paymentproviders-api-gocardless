using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

public class MandateImportEntryCreateRequestAmendment
{
    /// <summary>The creditor identifier of the direct debit originator. Required if mandate import scheme is <c>sepa</c>.</summary>
    [JsonProperty("original_creditor_id")]
    public string? OriginalCreditorId { get; set; }

    /// <summary>Data about the original mandate to be moved or modified.</summary>
    [JsonProperty("original_creditor_name")]
    public string? OriginalCreditorName { get; set; }

    /// <summary>The unique SEPA reference for the mandate being amended. Required if mandate import scheme is <c>sepa</c>.</summary>
    [JsonProperty("original_mandate_reference")]
    public string? OriginalMandateReference { get; set; }
}
