namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The reason you wish to block this payer, can currently be one of 'identity_fraud', 'no_intent_to_pay', 'unfair_chargeback'. If the reason isn't captured by one of the above then 'other' can be selected but you must provide a reason description.</summary>
public static class BlockReasonType
{
    public const string IdentityFraud = "identity_fraud";

    public const string NoIntentToPay = "no_intent_to_pay";

    public const string UnfairChargeback = "unfair_chargeback";

    public const string Other = "other";
}
