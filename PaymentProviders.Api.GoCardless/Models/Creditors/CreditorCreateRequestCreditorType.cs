namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The type of business of the creditor. Currently, <c>individual</c>, <c>company</c>, <c>charity</c>, <c>partnership</c>, and <c>trust</c> are supported.</summary>
public static class CreditorCreateRequestCreditorType
{
    public const string Company = "company";

    public const string Individual = "individual";

    public const string Charity = "charity";

    public const string Partnership = "partnership";

    public const string Trust = "trust";
}
