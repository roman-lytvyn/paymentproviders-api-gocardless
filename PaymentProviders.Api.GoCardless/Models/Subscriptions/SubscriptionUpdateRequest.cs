using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Updates a subscription object.</summary>
public class SubscriptionUpdateRequest
{
    /// <summary>Amount in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>The amount to be deducted from each payment as an app fee, to be paid to the partner integration which created the subscription, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("app_fee")]
    public long? AppFee { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Optional name for the subscription. This will be set as the description on each payment created. Must not exceed 255 characters.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>An optional payment reference. This will be set as the reference on each payment created and will appear on your customer's bank statement. See the documentation for the create payment endpoint for more details.</summary>
    [JsonProperty("payment_reference")]
    public string? PaymentReference { get; set; }

    /// <summary>On failure, automatically retry payments using intelligent retries. Default is <c>false</c>. Important: To be able to use intelligent retries, Success+ needs to be enabled in GoCardless dashboard.</summary>
    [JsonProperty("retry_if_possible")]
    public bool? RetryIfPossible { get; set; }
}
