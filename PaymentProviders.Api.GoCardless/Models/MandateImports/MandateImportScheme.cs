namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The scheme of the mandates to be imported. All mandates in a single mandate import must be for the same scheme.</summary>
public static class MandateImportScheme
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
