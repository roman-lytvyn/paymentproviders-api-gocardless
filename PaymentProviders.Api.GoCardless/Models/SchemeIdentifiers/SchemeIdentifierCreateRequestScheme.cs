namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The scheme which this scheme identifier applies to.</summary>
public static class SchemeIdentifierCreateRequestScheme
{
    public const string Ach = "ach";

    public const string Autogiro = "autogiro";

    public const string Bacs = "bacs";

    public const string Becs = "becs";

    public const string BecsNz = "becs_nz";

    public const string Betalingsservice = "betalingsservice";

    public const string FasterPayments = "faster_payments";

    public const string Pad = "pad";

    public const string PayTo = "pay_to";

    public const string Sepa = "sepa";

    public const string SepaCreditTransfer = "sepa_credit_transfer";

    public const string SepaInstantCreditTransfer = "sepa_instant_credit_transfer";
}
