using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a outbound payment import entry count resource.</summary>
public class OutboundPaymentImportEntryCounts
{
    /// <summary>Count of entries that encountered a terminal error during the outbound payment generation process.</summary>
    [JsonProperty("failed_to_process")]
    public long? FailedToProcess { get; set; }

    /// <summary>Count of entries that failed validation checks.</summary>
    [JsonProperty("invalid")]
    public long? Invalid { get; set; }

    /// <summary>Count of entries successfully converted into outbound payments after the import was authorised.</summary>
    [JsonProperty("processed")]
    public long? Processed { get; set; }

    /// <summary>The total number of entries included in the import.</summary>
    [JsonProperty("total")]
    public long? Total { get; set; }

    /// <summary>Count of entries that passed validation checks.</summary>
    [JsonProperty("valid")]
    public long? Valid { get; set; }

    /// <summary>Total count of entries checked against bank account holder verification services (e.g., CoP).</summary>
    [JsonProperty("verified")]
    public long? Verified { get; set; }

    /// <summary>Count of entries where the account holder name was a direct match.</summary>
    [JsonProperty("verified_with_full_match")]
    public long? VerifiedWithFullMatch { get; set; }

    /// <summary>Count of entries where the account holder name did not match the records.</summary>
    [JsonProperty("verified_with_no_match")]
    public long? VerifiedWithNoMatch { get; set; }

    /// <summary>Count of entries where the account holder name was a close match.</summary>
    [JsonProperty("verified_with_partial_match")]
    public long? VerifiedWithPartialMatch { get; set; }

    /// <summary>Count of entries where the verification service could not return a definitive result.</summary>
    [JsonProperty("verified_with_unable_to_match")]
    public long? VerifiedWithUnableToMatch { get; set; }
}
