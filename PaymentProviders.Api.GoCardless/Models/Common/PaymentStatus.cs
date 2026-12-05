namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>One of:</summary>
public static class PaymentStatus
{
    public const string PendingCustomerApproval = "pending_customer_approval";

    public const string PendingSubmission = "pending_submission";

    public const string Submitted = "submitted";

    public const string Confirmed = "confirmed";

    public const string PaidOut = "paid_out";

    public const string Cancelled = "cancelled";

    public const string CustomerApprovalDenied = "customer_approval_denied";

    public const string Failed = "failed";

    public const string ChargedBack = "charged_back";
}
