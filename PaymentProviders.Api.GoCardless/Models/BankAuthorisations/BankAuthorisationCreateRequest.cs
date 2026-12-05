using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Create a Bank Authorisation.</summary>
public class BankAuthorisationCreateRequest
{
    /// <summary>Linked resources.</summary>
    [JsonProperty("links")]
    public BankAuthorisationCreateRequestLinks? Links { get; set; }

    /// <summary>URL that the payer can be redirected to after authorising the payment.</summary>
    [JsonProperty("redirect_uri")]
    public string? RedirectUri { get; set; }
}
