namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Result of the verification, could be one of</summary>
public static class OutboundPaymentVerificationsRecipientBankAccountHolderVerificationResult
{
    public const string FullMatch = "full_match";

    public const string PartialMatch = "partial_match";

    public const string NoMatch = "no_match";

    public const string UnableToMatch = "unable_to_match";
}
