namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>A bank payment scheme. Set when a bank is the origin of the event.</summary>
public static class EventDetailsScheme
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

    public const string SepaCore = "sepa_core";

    public const string SepaCor1 = "sepa_cor1";

    public const string SepaCreditTransfer = "sepa_credit_transfer";

    public const string SepaInstantCreditTransfer = "sepa_instant_credit_transfer";
}
