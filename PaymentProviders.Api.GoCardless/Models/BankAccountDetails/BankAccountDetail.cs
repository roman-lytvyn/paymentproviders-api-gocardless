using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a bank account detail resource.</summary>
public class BankAccountDetail
{
    /// <summary>Base64 URL encoded encrypted payload, in this case bank details.</summary>
    [JsonProperty("ciphertext")]
    public string? Ciphertext { get; set; }

    /// <summary>Base64 URL encoded symmetric content encryption key, encrypted with the asymmetric key from your JWKS.</summary>
    [JsonProperty("encrypted_key")]
    public string? EncryptedKey { get; set; }

    /// <summary>Base64 URL encoded initialization vector, used during content encryption.</summary>
    [JsonProperty("iv")]
    public string? Iv { get; set; }

    /// <summary>Base64 URL encoded JWE header values, containing the following keys:</summary>
    [JsonProperty("protected")]
    public string? Protected { get; set; }

    /// <summary>Base64 URL encoded authentication tag, used to verify payload integrity during decryption.</summary>
    [JsonProperty("tag")]
    public string? Tag { get; set; }
}
