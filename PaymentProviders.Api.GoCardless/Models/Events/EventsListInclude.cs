namespace PaymentProviders.Api.GoCardless.Models;

public static class EventsListInclude
{
    public const string BillingRequest = "billing_request";

    public const string Creditor = "creditor";

    public const string Customer = "customer";

    public const string InstalmentSchedule = "instalment_schedule";

    public const string Mandate = "mandate";

    public const string OutboundPayment = "outbound_payment";

    public const string PayerAuthorisation = "payer_authorisation";

    public const string Payment = "payment";

    public const string PaymentAccountTransaction = "payment_account_transaction";

    public const string Payout = "payout";

    public const string Refund = "refund";

    public const string SchemeIdentifier = "scheme_identifier";

    public const string Subscription = "subscription";
}
