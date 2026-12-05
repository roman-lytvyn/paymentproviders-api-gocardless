namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>This field will decide how GoCardless handles settlement of funds from the customer.</summary>
public static class BillingRequestWithActionCreateWithActionsRequestPaymentRequestFundsSettlement
{
    public const string Managed = "managed";

    public const string Direct = "direct";
}
