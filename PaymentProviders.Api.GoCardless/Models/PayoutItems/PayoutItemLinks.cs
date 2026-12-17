using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this PayoutItem</summary>
public class PayoutItemLinks
{
    /// <summary>Unique identifier, beginning with "MD". Note that this prefix may not apply to mandates created before 2016. Present only for the items of type <c>payment_refunded</c>, <c>refund</c> and <c>refund_funds_returned</c>.</summary>
    [JsonProperty("mandate")]
    public string? Mandate { get; set; }

    /// <summary>Unique identifier, beginning with "PM".</summary>
    [JsonProperty("payment")]
    public string? Payment { get; set; }

    /// <summary>Unique identifier, beginning with "RF". Present only for the items of type <c>payment_refunded</c>, <c>refund</c> and <c>refund_funds_returned</c>.</summary>
    [JsonProperty("refund")]
    public string? Refund { get; set; }
}
