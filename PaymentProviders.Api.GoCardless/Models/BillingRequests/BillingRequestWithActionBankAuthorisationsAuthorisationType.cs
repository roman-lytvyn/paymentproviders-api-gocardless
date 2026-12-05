namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Type of authorisation, can be 'mandate', 'payment' or 'ais'.</summary>
public static class BillingRequestWithActionBankAuthorisationsAuthorisationType
{
    public const string Mandate = "mandate";

    public const string Payment = "payment";

    public const string Ais = "ais";
}
