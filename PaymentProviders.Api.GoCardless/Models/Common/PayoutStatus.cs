namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>One of:</summary>
public static class PayoutStatus
{
    public const string Pending = "pending";

    public const string Paid = "paid";

    public const string Bounced = "bounced";
}
