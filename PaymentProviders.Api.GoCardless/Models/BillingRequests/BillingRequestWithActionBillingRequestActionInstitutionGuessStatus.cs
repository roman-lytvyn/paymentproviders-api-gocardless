namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Describes whether we inferred the institution from the provided bank account details. One of:</summary>
public static class BillingRequestWithActionBillingRequestActionInstitutionGuessStatus
{
    public const string NotNeeded = "not_needed";

    public const string Pending = "pending";

    public const string Failed = "failed";

    public const string Success = "success";
}
