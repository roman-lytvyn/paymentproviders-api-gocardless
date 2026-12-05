namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Who initiated the event. One of:</summary>
public static class EventDetailsOrigin
{
    public const string Bank = "bank";

    public const string Api = "api";

    public const string Gocardless = "gocardless";

    public const string Customer = "customer";

    public const string Payer = "payer";
}
