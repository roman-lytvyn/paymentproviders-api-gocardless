namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The result of bank account holder verification, if performed.</summary>
public static class OutboundPaymentImportEntryVerificationResult
{
    public const string FullMatch = "full_match";

    public const string PartialMatch = "partial_match";

    public const string NoMatch = "no_match";

    public const string UnableToMatch = "unable_to_match";
}
