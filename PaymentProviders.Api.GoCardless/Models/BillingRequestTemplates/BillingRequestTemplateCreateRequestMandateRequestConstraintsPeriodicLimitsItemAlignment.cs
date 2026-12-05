namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The alignment of the period. Defaults to <c>creation_date</c> if not specified.</summary>
public static class BillingRequestTemplateCreateRequestMandateRequestConstraintsPeriodicLimitsItemAlignment
{
    public const string Calendar = "calendar";

    public const string CreationDate = "creation_date";
}
