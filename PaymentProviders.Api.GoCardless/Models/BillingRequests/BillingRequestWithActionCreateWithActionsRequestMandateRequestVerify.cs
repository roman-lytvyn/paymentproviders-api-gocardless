namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Verification preference for the mandate. One of:</summary>
public static class BillingRequestWithActionCreateWithActionsRequestMandateRequestVerify
{
    public const string Minimum = "minimum";

    public const string Recommended = "recommended";

    public const string WhenAvailable = "when_available";

    public const string Always = "always";
}
