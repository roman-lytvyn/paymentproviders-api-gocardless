namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The status of the mandate import.</summary>
public static class MandateImportStatus
{
    public const string Created = "created";

    public const string Submitted = "submitted";

    public const string Cancelled = "cancelled";

    public const string Processing = "processing";

    public const string Processed = "processed";
}
