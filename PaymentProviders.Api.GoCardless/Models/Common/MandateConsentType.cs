namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>(Optional) Specifies the type of authorisation agreed between the payer and merchant. It can be set to one-off, recurring or standing for ACH, or single, recurring and sporadic for PAD.</summary>
public static class MandateConsentType
{
    public const string OneOff = "one_off";

    public const string Single = "single";

    public const string Recurring = "recurring";

    public const string Standing = "standing";

    public const string Sporadic = "sporadic";
}
