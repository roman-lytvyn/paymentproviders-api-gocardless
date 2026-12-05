namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>This field is ACH specific, sometimes referred to as SEC code.</summary>
public static class BillingRequestWithActionBillingRequestsMandateRequestAuthorisationSource
{
    public const string Web = "web";

    public const string Telephone = "telephone";

    public const string Paper = "paper";
}
