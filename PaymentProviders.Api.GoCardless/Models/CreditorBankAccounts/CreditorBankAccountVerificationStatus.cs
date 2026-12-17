namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Verification status of the Bank Account. Can be one of <c>pending</c>, <c>in_review</c> or <c>successful</c></summary>
public static class CreditorBankAccountVerificationStatus
{
    public const string Pending = "pending";

    public const string InReview = "in_review";

    public const string Successful = "successful";

    public const string CouldNotVerify = "could_not_verify";
}
