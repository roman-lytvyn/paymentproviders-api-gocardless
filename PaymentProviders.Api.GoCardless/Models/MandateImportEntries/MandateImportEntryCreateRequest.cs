using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>For an existing mandate import, this endpoint can be used to add individual mandates to be imported into GoCardless.</summary>
public class MandateImportEntryCreateRequest
{
    [JsonProperty("amendment")]
    public MandateImportEntryCreateRequestAmendment? Amendment { get; set; }

    [JsonProperty("bank_account")]
    public MandateImportEntryCreateRequestBankAccount? BankAccount { get; set; }

    [JsonProperty("customer")]
    public MandateImportEntryCreateRequestCustomer? Customer { get; set; }

    /// <summary>Linked resources.</summary>
    [JsonProperty("links")]
    public MandateImportEntryCreateRequestLinks? Links { get; set; }

    [JsonProperty("mandate")]
    public MandateImportEntryCreateRequestMandate? Mandate { get; set; }

    /// <summary>A unique identifier for this entry, which you can use (once the import has been processed by GoCardless) to identify the records that have been created. Limited to 255 characters.</summary>
    [JsonProperty("record_identifier")]
    public string? RecordIdentifier { get; set; }
}
