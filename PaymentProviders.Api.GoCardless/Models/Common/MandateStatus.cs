namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>One of:</summary>
public static class MandateStatus
{
    public const string PendingCustomerApproval = "pending_customer_approval";

    public const string PendingSubmission = "pending_submission";

    public const string Submitted = "submitted";

    public const string Active = "active";

    public const string Failed = "failed";

    public const string Cancelled = "cancelled";

    public const string Expired = "expired";

    public const string Consumed = "consumed";

    public const string Blocked = "blocked";

    public const string SuspendedByPayer = "suspended_by_payer";
}
