namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Type of entity we will seek to match against when blocking the mandate. This can currently be one of 'email', 'email_domain', 'bank_account', or 'bank_name'.</summary>
public static class BlockBlockType
{
    public const string Email = "email";

    public const string EmailDomain = "email_domain";

    public const string BankAccount = "bank_account";

    public const string BankName = "bank_name";
}
