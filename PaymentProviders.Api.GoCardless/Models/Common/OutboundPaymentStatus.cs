namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>One of:</summary>
public static class OutboundPaymentStatus
{
    public const string Verifying = "verifying";

    public const string PendingApproval = "pending_approval";

    public const string Scheduled = "scheduled";

    public const string Executing = "executing";

    public const string Executed = "executed";

    public const string Cancelled = "cancelled";

    public const string Failed = "failed";
}
