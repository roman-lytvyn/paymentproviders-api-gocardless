namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>A bank payment scheme. Currently "ach", "autogiro", "bacs", "becs", "becs_nz", "betalingsservice", "faster_payments", "pad", "pay_to" and "sepa_core" are supported.</summary>
public static class MandateImportCreateRequestScheme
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
}
