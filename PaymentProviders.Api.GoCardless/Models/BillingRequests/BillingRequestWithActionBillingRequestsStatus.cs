namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>One of:</summary>
public static class BillingRequestWithActionBillingRequestsStatus
{
    public const string Pending = "pending";

    public const string ReadyToFulfil = "ready_to_fulfil";

    public const string Fulfilling = "fulfilling";

    public const string Fulfilled = "fulfilled";

    public const string Cancelled = "cancelled";
}
