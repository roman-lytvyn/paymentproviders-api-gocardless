namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The type of the export</summary>
public static class ExportExportType
{
    public const string PaymentsIndex = "payments_index";

    public const string EventsIndex = "events_index";

    public const string RefundsIndex = "refunds_index";

    public const string PayoutsIndex = "payouts_index";

    public const string CustomersIndex = "customers_index";

    public const string SubscriptionsIndex = "subscriptions_index";

    public const string PaymentEvents = "payment_events";

    public const string SubscriptionEvents = "subscription_events";

    public const string PayoutEvents = "payout_events";

    public const string RefundEvents = "refund_events";

    public const string MandateEvents = "mandate_events";

    public const string PayoutEventsBreakdown = "payout_events_breakdown";

    public const string PayoutEventsReconciliation = "payout_events_reconciliation";

    public const string PayoutTransactionsBreakdown = "payout_transactions_breakdown";

    public const string PayoutTransactionsReconciliation = "payout_transactions_reconciliation";

    public const string AuthorisationRequests = "authorisation_requests";

    public const string CustomerBankAccounts = "customer_bank_accounts";

    public const string Users = "users";

    public const string OrganisationAuthorisations = "organisation_authorisations";

    public const string AppConnectedOrganisations = "app_connected_organisations";

    public const string GcInvalidAuthorisationRequests = "gc_invalid_authorisation_requests";

    public const string PartnerFees = "partner_fees";

    public const string PaymentsImportTemplate = "payments_import_template";

    public const string PaymentAccountStatement = "payment_account_statement";

    public const string OutboundPaymentsIndex = "outbound_payments_index";

    public const string PaymentAccountTransactions = "payment_account_transactions";
}
