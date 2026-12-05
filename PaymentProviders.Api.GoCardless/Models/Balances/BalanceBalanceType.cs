namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Type of the balance. Could be one of</summary>
public static class BalanceBalanceType
{
    public const string ConfirmedFunds = "confirmed_funds";

    public const string PendingPayouts = "pending_payouts";

    public const string PendingPaymentsSubmitted = "pending_payments_submitted";
}
