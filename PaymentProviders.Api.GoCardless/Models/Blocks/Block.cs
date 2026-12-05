using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a block resource.</summary>
public class Block
{
    /// <summary>Shows if the block is active or disabled. Only active blocks will be used when deciding if a mandate should be blocked.</summary>
    [JsonProperty("active")]
    public bool? Active { get; set; }

    /// <summary>Type of entity we will seek to match against when blocking the mandate. This can currently be one of 'email', 'email_domain', 'bank_account', or 'bank_name'.</summary>
    /// <seealso cref="BlockBlockType"/>
    [JsonProperty("block_type")]
    public string? BlockType { get; set; }

    /// <summary>Fixed timestamp, recording when this resource was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Unique identifier, beginning with "BLC".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>This field is required if the reason_type is other. It should be a description of the reason for why you wish to block this payer and why it does not align with the given reason_types. This is intended to help us improve our knowledge of types of fraud.</summary>
    [JsonProperty("reason_description")]
    public string? ReasonDescription { get; set; }

    /// <summary>The reason you wish to block this payer, can currently be one of 'identity_fraud', 'no_intent_to_pay', 'unfair_chargeback'. If the reason isn't captured by one of the above then 'other' can be selected but you must provide a reason description.</summary>
    /// <seealso cref="BlockReasonType"/>
    [JsonProperty("reason_type")]
    public string? ReasonType { get; set; }

    /// <summary>This field is a reference to the value you wish to block. This may be the raw value (in the case of emails or email domains) or the ID of the resource (in the case of bank accounts and bank names). This means in order to block a specific bank account (even if you wish to block generically by name) it must already have been created as a resource.</summary>
    [JsonProperty("resource_reference")]
    public string? ResourceReference { get; set; }

    /// <summary>Fixed timestamp, recording when this resource was updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
