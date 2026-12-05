namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The creditor's verification status, indicating whether they can yet receive payouts. For more details on handling verification as a partner, see our "Helping your users get verified" guide. One of:</summary>
public static class CreditorVerificationStatus
{
    public const string Successful = "successful";

    public const string InReview = "in_review";

    public const string ActionRequired = "action_required";
}
