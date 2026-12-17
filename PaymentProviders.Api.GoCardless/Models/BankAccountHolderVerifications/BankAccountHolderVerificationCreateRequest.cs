using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Verify the account holder of the bank account. A complete verification can be attached when creating an outbound payment. This endpoint allows partner merchants to create Confirmation of Payee checks on customer bank accounts before sending outbound payments.</summary>
public class BankAccountHolderVerificationCreateRequest
{
    /// <summary>Linked resources.</summary>
    [JsonProperty("links")]
    public BankAccountHolderVerificationCreateRequestLinks? Links { get; set; }

    /// <summary>An alphanumeric reference code used by some financial institutions to identify an individual account.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>Type of the verification that has been performed eg. Confirmation of Payee</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
