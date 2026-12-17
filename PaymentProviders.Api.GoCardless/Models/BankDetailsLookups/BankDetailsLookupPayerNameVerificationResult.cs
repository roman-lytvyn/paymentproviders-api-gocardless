namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The result of the payer name verification check performed during the lookup. <c>null</c> if no check was performed.</summary>
public static class BankDetailsLookupPayerNameVerificationResult
{
    public const string Full = "full";

    public const string Close = "close";

    public const string CannotPerformVerification = "cannot_perform_verification";
}
