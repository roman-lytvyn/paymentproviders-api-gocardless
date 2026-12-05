namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The status of the outbound payment import.</summary>
public static class OutboundPaymentImportStatus
{
    public const string Created = "created";

    public const string Validating = "validating";

    public const string Valid = "valid";

    public const string Invalid = "invalid";

    public const string Processing = "processing";

    public const string Processed = "processed";

    public const string Cancelled = "cancelled";
}
