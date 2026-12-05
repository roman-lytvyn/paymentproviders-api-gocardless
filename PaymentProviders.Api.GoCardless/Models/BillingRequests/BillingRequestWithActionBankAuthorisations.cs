using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request with action bank authorisation resource.</summary>
public class BillingRequestWithActionBankAuthorisations
{
    /// <summary>Type of authorisation, can be 'mandate', 'payment' or 'ais'.</summary>
    /// <seealso cref="BillingRequestWithActionBankAuthorisationsAuthorisationType"/>
    [JsonProperty("authorisation_type")]
    public string? AuthorisationType { get; set; }

    /// <summary>Fixed timestamp, recording when the user has been authorised.</summary>
    [JsonProperty("authorised_at")]
    public string? AuthorisedAt { get; set; }

    /// <summary>Timestamp when the flow was created</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Timestamp when the url will expire. Each authorisation url currently lasts for 15 minutes, but this can vary by bank.</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>Unique identifier, beginning with "BAU".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Fixed timestamp, recording when the authorisation URL has been visited.</summary>
    [JsonProperty("last_visited_at")]
    public string? LastVisitedAt { get; set; }

    /// <summary>Resources linked to this BillingRequestWithActionBankAuthorisations.</summary>
    [JsonProperty("links")]
    public BillingRequestWithActionBankAuthorisationsLinks? Links { get; set; }

    /// <summary>URL to a QR code PNG image of the bank authorisation url. This QR code can be used as an alternative to providing the <c>url</c> to the payer to allow them to authorise with their mobile devices.</summary>
    [JsonProperty("qr_code_url")]
    public string? QrCodeUrl { get; set; }

    /// <summary>URL that the payer can be redirected to after authorising the payment.</summary>
    [JsonProperty("redirect_uri")]
    public string? RedirectUri { get; set; }

    /// <summary>URL for an oauth flow that will allow the user to authorise the payment</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}
