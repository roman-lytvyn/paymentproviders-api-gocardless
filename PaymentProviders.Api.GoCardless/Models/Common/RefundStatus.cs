namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>One of:</summary>
public static class RefundStatus
{
    public const string Created = "created";

    public const string PendingSubmission = "pending_submission";

    public const string Submitted = "submitted";

    public const string Paid = "paid";

    public const string Cancelled = "cancelled";

    public const string Bounced = "bounced";

    public const string FundsReturned = "funds_returned";
}
