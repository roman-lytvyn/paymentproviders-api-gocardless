using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a transferred mandate resource.</summary>
public class TransferredMandate
{
    /// <summary>Encrypted customer bank account details, containing: <c>iban</c>, <c>account_holder_name</c>, <c>swift_bank_code</c>, <c>swift_branch_code</c>, <c>swift_account_number</c></summary>
    [JsonProperty("encrypted_customer_bank_details")]
    public string? EncryptedCustomerBankDetails { get; set; }

    /// <summary>Random AES-256 key used to encrypt bank account details, itself encrypted with your public key.</summary>
    [JsonProperty("encrypted_decryption_key")]
    public string? EncryptedDecryptionKey { get; set; }

    /// <summary>Resources linked to this TransferredMandate.</summary>
    [JsonProperty("links")]
    public TransferredMandateLinks? Links { get; set; }

    /// <summary>The ID of an RSA-2048 public key, from your JWKS, used to encrypt the AES key.</summary>
    [JsonProperty("public_key_id")]
    public string? PublicKeyId { get; set; }
}
