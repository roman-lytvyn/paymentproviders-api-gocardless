using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a outbound payment import resource.</summary>
public class OutboundPaymentImport
{
    /// <summary>The sum of all import entry amounts, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("amount_sum")]
    public long? AmountSum { get; set; }

    /// <summary>The link to the GoCardless dashboard to review and authorise the import</summary>
    [JsonProperty("authorisation_url")]
    public string? AuthorisationUrl { get; set; }

    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>ISO 4217 currency. Currently only "GBP" is supported.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Represents a outbound payment import entry count resource.</summary>
    [JsonProperty("entry_counts")]
    public OutboundPaymentImportEntryCounts? EntryCounts { get; set; }

    /// <summary>Unique identifier, beginning with "IM".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Resources linked to this OutboundPaymentImport.</summary>
    [JsonProperty("links")]
    public OutboundPaymentImportLinks? Links { get; set; }

    /// <summary>The status of the outbound payment import.</summary>
    /// <seealso cref="OutboundPaymentImportStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
