namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>ISO 4217 code for the currency in which amounts will be paid out (after foreign exchange). Currently "AUD", "CAD", "DKK", "EUR", "GBP", "NZD", "SEK" and "USD" are supported. Present only if payouts will be (or were) made via foreign exchange.</summary>
public static class CreditorFxPayoutCurrency
{
    public const string Aud = "AUD";

    public const string Cad = "CAD";

    public const string Dkk = "DKK";

    public const string Eur = "EUR";

    public const string Gbp = "GBP";

    public const string Nzd = "NZD";

    public const string Sek = "SEK";

    public const string Usd = "USD";
}
