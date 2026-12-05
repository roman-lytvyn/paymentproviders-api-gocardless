namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Bank account type. Required for USD-denominated bank accounts. Must not be provided for bank accounts in other currencies. See local details for more information.</summary>
public static class BillingRequestWithActionCreateWithActionsRequestActionsCollectBankAccountAccountType
{
    public const string Savings = "savings";

    public const string Checking = "checking";
}
