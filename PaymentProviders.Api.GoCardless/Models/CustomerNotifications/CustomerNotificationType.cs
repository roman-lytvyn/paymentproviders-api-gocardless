namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The type of notification the customer shall receive.</summary>
public static class CustomerNotificationType
{
    public const string PaymentCreated = "payment_created";

    public const string PaymentCancelled = "payment_cancelled";

    public const string MandateCreated = "mandate_created";

    public const string MandateBlocked = "mandate_blocked";

    public const string SubscriptionCreated = "subscription_created";

    public const string SubscriptionCancelled = "subscription_cancelled";

    public const string InstalmentScheduleCreated = "instalment_schedule_created";

    public const string InstalmentScheduleCancelled = "instalment_schedule_cancelled";
}
