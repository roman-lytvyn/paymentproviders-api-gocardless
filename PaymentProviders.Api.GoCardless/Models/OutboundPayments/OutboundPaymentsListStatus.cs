namespace PaymentProviders.Api.GoCardless.Models;

public static class OutboundPaymentsListStatus
{
    public const string Verifying = "verifying";

    public const string PendingApproval = "pending_approval";

    public const string Scheduled = "scheduled";

    public const string Executing = "executing";

    public const string Executed = "executed";

    public const string Cancelled = "cancelled";

    public const string Failed = "failed";
}
