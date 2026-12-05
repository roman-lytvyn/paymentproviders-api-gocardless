namespace PaymentProviders.Api.GoCardless.Models;

public static class InstalmentSchedulesListStatus
{
    public const string Pending = "pending";

    public const string Active = "active";

    public const string CreationFailed = "creation_failed";

    public const string Completed = "completed";

    public const string Cancelled = "cancelled";

    public const string Errored = "errored";
}
