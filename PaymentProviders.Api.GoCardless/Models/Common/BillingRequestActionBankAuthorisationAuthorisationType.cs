namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>What type of bank authorisations are supported on this billing request</summary>
public static class BillingRequestActionBankAuthorisationAuthorisationType
{
    public const string Payment = "payment";

    public const string Mandate = "mandate";

    public const string Ais = "ais";
}
