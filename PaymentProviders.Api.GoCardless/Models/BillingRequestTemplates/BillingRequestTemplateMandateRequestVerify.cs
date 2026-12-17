namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Verification preference for the mandate.</summary>
public static class BillingRequestTemplateMandateRequestVerify
{
    public const string Minimum = "minimum";

    public const string Recommended = "recommended";

    public const string WhenAvailable = "when_available";

    public const string Always = "always";
}
