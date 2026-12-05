namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>One of:</summary>
public static class PayerAuthorisationStatus
{
    public const string Created = "created";

    public const string Submitted = "submitted";

    public const string Confirmed = "confirmed";

    public const string Completed = "completed";

    public const string Failed = "failed";
}
