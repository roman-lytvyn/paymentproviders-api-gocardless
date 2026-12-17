namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Indicates how a Variable Recurring Payment (VRP) is initiated, by or on behalf of the payer.</summary>
public static class PaymentCreateRequestPsuInteractionType
{
    public const string InSession = "in_session";

    public const string OffSession = "off_session";
}
