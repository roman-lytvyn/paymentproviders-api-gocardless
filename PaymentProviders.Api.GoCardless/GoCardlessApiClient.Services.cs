using PaymentProviders.Api.GoCardless.Services;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless;

public sealed partial class GoCardlessApiClient
{
    public BalancesService Balances { get; private set; } = null!;

    public BankAccountDetailsService BankAccountDetails { get; private set; } = null!;

    public BankAccountHolderVerificationsService BankAccountHolderVerifications { get; private set; } = null!;

    public BankAuthorisationsService BankAuthorisations { get; private set; } = null!;

    public BankDetailsLookupsService BankDetailsLookups { get; private set; } = null!;

    public BillingRequestFlowsService BillingRequestFlows { get; private set; } = null!;

    public BillingRequestsService BillingRequests { get; private set; } = null!;

    public BillingRequestTemplatesService BillingRequestTemplates { get; private set; } = null!;

    public BlocksService Blocks { get; private set; } = null!;

    public CreditorBankAccountsService CreditorBankAccounts { get; private set; } = null!;

    public CreditorsService Creditors { get; private set; } = null!;

    public CurrencyExchangeRatesService CurrencyExchangeRates { get; private set; } = null!;

    public CustomerBankAccountsService CustomerBankAccounts { get; private set; } = null!;

    public CustomerNotificationsService CustomerNotifications { get; private set; } = null!;

    public CustomersService Customers { get; private set; } = null!;

    public EventsService Events { get; private set; } = null!;

    public ExportsService Exports { get; private set; } = null!;

    public FundsAvailabilityService FundsAvailability { get; private set; } = null!;

    public InstalmentSchedulesService InstalmentSchedules { get; private set; } = null!;

    public InstitutionsService Institutions { get; private set; } = null!;

    public LogosService Logos { get; private set; } = null!;

    public MandateImportEntriesService MandateImportEntries { get; private set; } = null!;

    public MandateImportsService MandateImports { get; private set; } = null!;

    public MandatePdfsService MandatePdfs { get; private set; } = null!;

    public MandatesService Mandates { get; private set; } = null!;

    public NegativeBalanceLimitsService NegativeBalanceLimits { get; private set; } = null!;

    public OutboundPaymentImportEntriesService OutboundPaymentImportEntries { get; private set; } = null!;

    public OutboundPaymentImportsService OutboundPaymentImports { get; private set; } = null!;

    public OutboundPaymentsService OutboundPayments { get; private set; } = null!;

    public PayerThemesService PayerThemes { get; private set; } = null!;

    public PaymentAccountsService PaymentAccounts { get; private set; } = null!;

    public PaymentAccountTransactionsService PaymentAccountTransactions { get; private set; } = null!;

    public PaymentsService Payments { get; private set; } = null!;

    public PayoutItemsService PayoutItems { get; private set; } = null!;

    public PayoutsService Payouts { get; private set; } = null!;

    public RefundsService Refunds { get; private set; } = null!;

    public ScenarioSimulatorsService ScenarioSimulators { get; private set; } = null!;

    public SchemeIdentifiersService SchemeIdentifiers { get; private set; } = null!;

    public SubscriptionsService Subscriptions { get; private set; } = null!;

    public TaxRatesService TaxRates { get; private set; } = null!;

    public TransferredMandatesService TransferredMandates { get; private set; } = null!;

    public VerificationDetailsService VerificationDetails { get; private set; } = null!;

    public WebhooksService Webhooks { get; private set; } = null!;

    private void CreateServices(GoCardlessTransport transport)
    {
        Balances = new BalancesService(transport);
        BankAccountDetails = new BankAccountDetailsService(transport);
        BankAccountHolderVerifications = new BankAccountHolderVerificationsService(transport);
        BankAuthorisations = new BankAuthorisationsService(transport);
        BankDetailsLookups = new BankDetailsLookupsService(transport);
        BillingRequestFlows = new BillingRequestFlowsService(transport);
        BillingRequests = new BillingRequestsService(transport);
        BillingRequestTemplates = new BillingRequestTemplatesService(transport);
        Blocks = new BlocksService(transport);
        CreditorBankAccounts = new CreditorBankAccountsService(transport);
        Creditors = new CreditorsService(transport);
        CurrencyExchangeRates = new CurrencyExchangeRatesService(transport);
        CustomerBankAccounts = new CustomerBankAccountsService(transport);
        CustomerNotifications = new CustomerNotificationsService(transport);
        Customers = new CustomersService(transport);
        Events = new EventsService(transport);
        Exports = new ExportsService(transport);
        FundsAvailability = new FundsAvailabilityService(transport);
        InstalmentSchedules = new InstalmentSchedulesService(transport);
        Institutions = new InstitutionsService(transport);
        Logos = new LogosService(transport);
        MandateImportEntries = new MandateImportEntriesService(transport);
        MandateImports = new MandateImportsService(transport);
        MandatePdfs = new MandatePdfsService(transport);
        Mandates = new MandatesService(transport);
        NegativeBalanceLimits = new NegativeBalanceLimitsService(transport);
        OutboundPaymentImportEntries = new OutboundPaymentImportEntriesService(transport);
        OutboundPaymentImports = new OutboundPaymentImportsService(transport);
        OutboundPayments = new OutboundPaymentsService(transport);
        PayerThemes = new PayerThemesService(transport);
        PaymentAccounts = new PaymentAccountsService(transport);
        PaymentAccountTransactions = new PaymentAccountTransactionsService(transport);
        Payments = new PaymentsService(transport);
        PayoutItems = new PayoutItemsService(transport);
        Payouts = new PayoutsService(transport);
        Refunds = new RefundsService(transport);
        ScenarioSimulators = new ScenarioSimulatorsService(transport);
        SchemeIdentifiers = new SchemeIdentifiersService(transport);
        Subscriptions = new SubscriptionsService(transport);
        TaxRates = new TaxRatesService(transport);
        TransferredMandates = new TransferredMandatesService(transport);
        VerificationDetails = new VerificationDetailsService(transport);
        Webhooks = new WebhooksService(transport);
    }
}
