namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The status of the scheme identifier. Only <c>active</c> scheme identifiers will be applied to a creditor and used against payments.</summary>
public static class CreditorSchemeIdentifierStatus
{
    public const string Pending = "pending";

    public const string Active = "active";
}
