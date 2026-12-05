namespace PaymentProviders.Api.GoCardless.Models;

public static class OutboundPaymentImportsListStatus
{
    public const string Created = "created";

    public const string Validating = "validating";

    public const string Valid = "valid";

    public const string Invalid = "invalid";

    public const string Processing = "processing";

    public const string Processed = "processed";

    public const string Cancelled = "cancelled";
}
