namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>One of:</summary>
public static class SubscriptionStatus
{
    public const string PendingCustomerApproval = "pending_customer_approval";

    public const string CustomerApprovalDenied = "customer_approval_denied";

    public const string Active = "active";

    public const string Finished = "finished";

    public const string Cancelled = "cancelled";

    public const string Paused = "paused";
}
