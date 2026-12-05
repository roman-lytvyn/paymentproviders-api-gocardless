namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The repeating period for this mandate</summary>
public static class MandateConsentParametersPeriod
{
    public const string Day = "day";

    public const string Week = "week";

    public const string Month = "month";

    public const string Year = "year";

    public const string Flexible = "flexible";
}
