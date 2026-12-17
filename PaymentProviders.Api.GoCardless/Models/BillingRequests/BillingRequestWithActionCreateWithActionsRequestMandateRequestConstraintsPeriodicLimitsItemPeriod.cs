namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The repeating period for this mandate. Required whenever a periodic limit is provided (for both VRP and PayTo). If periodic_limits is omitted entirely for PayTo, this defaults to flexible.</summary>
public static class BillingRequestWithActionCreateWithActionsRequestMandateRequestConstraintsPeriodicLimitsItemPeriod
{
    public const string Day = "day";

    public const string Week = "week";

    public const string Month = "month";

    public const string Year = "year";

    public const string Flexible = "flexible";
}
