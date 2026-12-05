namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Whether a payout contains merchant revenue or partner fees.</summary>
public static class PayoutPayoutType
{
    public const string Merchant = "merchant";

    public const string Partner = "partner";
}
