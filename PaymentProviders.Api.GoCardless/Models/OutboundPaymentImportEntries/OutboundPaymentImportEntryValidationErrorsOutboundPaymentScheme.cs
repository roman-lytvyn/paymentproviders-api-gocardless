namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Bank payment scheme to process the outbound payment. Currently only "faster_payments" (GBP) is supported.</summary>
public static class OutboundPaymentImportEntryValidationErrorsOutboundPaymentScheme
{
    public const string FasterPayments = "faster_payments";

    public const string Bacs = "bacs";
}
