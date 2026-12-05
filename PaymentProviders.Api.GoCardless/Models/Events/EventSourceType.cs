namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The type of the event's source.</summary>
public static class EventSourceType
{
    public const string App = "app";

    public const string User = "user";

    public const string GcTeam = "gc_team";

    public const string AccessToken = "access_token";

    public const string BillingRequest = "billing_request";

    public const string BillingRequestFlow = "billing_request_flow";

    public const string Dropin = "dropin";

    public const string HostedPaymentPage = "hosted_payment_page";
}
