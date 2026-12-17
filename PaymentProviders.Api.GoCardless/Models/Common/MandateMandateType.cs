namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Mandate type</summary>
public static class MandateMandateType
{
    public const string BankDebit = "bank_debit";

    public const string Instant = "instant";

    public const string Recurring = "recurring";

    public const string VrpCommercial = "vrp_commercial";

    public const string VrpSweeping = "vrp_sweeping";
}
