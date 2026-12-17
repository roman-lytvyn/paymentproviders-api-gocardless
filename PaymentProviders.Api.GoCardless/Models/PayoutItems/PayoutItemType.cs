namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The type of the credit (positive) or debit (negative) item in the payout (inclusive of VAT if applicable). One of:</summary>
public static class PayoutItemType
{
    public const string PaymentPaidOut = "payment_paid_out";

    public const string PaymentFailed = "payment_failed";

    public const string PaymentChargedBack = "payment_charged_back";

    public const string PaymentRefunded = "payment_refunded";

    public const string Refund = "refund";

    public const string GocardlessFee = "gocardless_fee";

    public const string AppFee = "app_fee";

    public const string RevenueShare = "revenue_share";

    public const string SurchargeFee = "surcharge_fee";

    public const string RefundFundsReturned = "refund_funds_returned";
}
