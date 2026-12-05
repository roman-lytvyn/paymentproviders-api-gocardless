using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a mandate import entry link resource.</summary>
public class MandateImportEntryLinks
{
    /// <summary>The ID of the customer which was created when the mandate import was processed.</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }

    /// <summary>The ID of the customer bank account which was created when the mandate import was processed.</summary>
    [JsonProperty("customer_bank_account")]
    public string? CustomerBankAccount { get; set; }

    /// <summary>The ID of the mandate which was created when the mandate import was processed.</summary>
    [JsonProperty("mandate")]
    public string? Mandate { get; set; }

    /// <summary>The ID of the mandate import. This is returned when you create a Mandate Import.</summary>
    [JsonProperty("mandate_import")]
    public string? MandateImport { get; set; }
}
