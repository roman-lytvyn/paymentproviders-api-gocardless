namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The result of the payer name verification check performed when the bank account was created. Only present if a check was performed.</summary>
public static class BillingRequestWithActionBillingRequestsResourcesCustomerBankAccountPayerNameVerificationResult
{
    public const string Full = "full";

    public const string Close = "close";

    public const string CannotPerformVerification = "cannot_perform_verification";
}
