using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Creates new blocks for a given reference. By default blocks will be active. Returns 201 if at least one block was created. Returns 200 if there were no new blocks created.</summary>
public class BlockBlockByRefRequest
{
    /// <summary>Shows if the block is active or disabled. Only active blocks will be used when deciding if a mandate should be blocked.</summary>
    [JsonProperty("active")]
    public bool? Active { get; set; }

    /// <summary>This field is required if the reason_type is other. It should be a description of the reason for why you wish to block this payer and why it does not align with the given reason_types. This is intended to help us improve our knowledge of types of fraud.</summary>
    [JsonProperty("reason_description")]
    public string? ReasonDescription { get; set; }

    /// <summary>The reason you wish to block this payer, can currently be one of 'identity_fraud', 'no_intent_to_pay', 'unfair_chargeback'. If the reason isn't captured by one of the above then 'other' can be selected but you must provide a reason description.</summary>
    [JsonProperty("reason_type")]
    public string? ReasonType { get; set; }

    /// <summary>Type of entity we will seek to get the associated emails and bank accounts to create blocks from. This can currently be one of 'customer' or 'mandate'.</summary>
    [JsonProperty("reference_type")]
    public string? ReferenceType { get; set; }

    /// <summary>This field is a reference to the entity you wish to block based on its emails and bank accounts. This may be the ID of a customer or a mandate. This means in order to block by reference the entity must have already been created as a resource.</summary>
    [JsonProperty("reference_value")]
    public string? ReferenceValue { get; set; }
}
