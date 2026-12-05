namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The resource type for this event.</summary>
public static class GoCardlessEventResourceType
{
    public const string BillingRequests = "billing_requests";

    public const string Creditors = "creditors";

    public const string Customers = "customers";

    public const string Exports = "exports";

    public const string InstalmentSchedules = "instalment_schedules";

    public const string Mandates = "mandates";

    public const string Organisations = "organisations";

    public const string OutboundPayments = "outbound_payments";

    public const string PayerAuthorisations = "payer_authorisations";

    public const string Payments = "payments";

    public const string PaymentAccountTransactions = "payment_account_transactions";

    public const string Payouts = "payouts";

    public const string Refunds = "refunds";

    public const string SchemeIdentifiers = "scheme_identifiers";

    public const string Subscriptions = "subscriptions";
}
