namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The direction of the transaction. Debits mean money leaving the account (e.g. outbound payment), while credits signify money coming in (e.g. manual top-up).</summary>
public static class PaymentAccountTransactionDirection
{
    public const string Credit = "credit";

    public const string Debit = "debit";
}
