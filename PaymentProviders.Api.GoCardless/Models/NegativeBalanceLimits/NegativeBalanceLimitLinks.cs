using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Resources linked to this NegativeBalanceLimit</summary>
public class NegativeBalanceLimitLinks
{
    /// <summary>ID of the creator_user who created this limit</summary>
    [JsonProperty("creator_user")]
    public string? CreatorUser { get; set; }

    /// <summary>ID of creditor which this limit relates to</summary>
    [JsonProperty("creditor")]
    public string? Creditor { get; set; }
}
