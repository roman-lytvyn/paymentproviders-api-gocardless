using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a payer authorisation resource.</summary>
public class PayerAuthorisation
{
    /// <summary>All details required for the creation of a Customer Bank Account.</summary>
    [JsonProperty("bank_account")]
    public PayerAuthorisationBankAccount? BankAccount { get; set; }

    /// <summary>Timestamp, recording when this Payer Authorisation was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>All details required for the creation of a Customer.</summary>
    [JsonProperty("customer")]
    public PayerAuthorisationCustomer? Customer { get; set; }

    /// <summary>Unique identifier, beginning with "PA".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>An array of fields which are missing and is required to set up the mandate.</summary>
    [JsonProperty("incomplete_fields")]
    public List<PayerAuthorisationIncompleteField>? IncompleteFields { get; set; }

    /// <summary>Resources linked to this PayerAuthorisation.</summary>
    [JsonProperty("links")]
    public PayerAuthorisationLinks? Links { get; set; }

    /// <summary>All details required for the creation of a Mandate.</summary>
    [JsonProperty("mandate")]
    public PayerAuthorisationMandate? Mandate { get; set; }

    /// <summary>One of:</summary>
    /// <seealso cref="PayerAuthorisationStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
