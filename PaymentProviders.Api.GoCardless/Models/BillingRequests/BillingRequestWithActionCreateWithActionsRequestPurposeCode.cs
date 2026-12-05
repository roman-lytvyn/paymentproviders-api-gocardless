namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Specifies the high-level purpose/category of a mandate and/or payment using a set of pre-defined categories. Provides context on the nature and reason for the payment to facilitate processing and compliance. See Billing Request Purpose Codes for the complete list of valid codes.</summary>
public static class BillingRequestWithActionCreateWithActionsRequestPurposeCode
{
    public const string Mortgage = "mortgage";

    public const string Utility = "utility";

    public const string Loan = "loan";

    public const string DependantSupport = "dependant_support";

    public const string Gambling = "gambling";

    public const string Retail = "retail";

    public const string Salary = "salary";

    public const string Personal = "personal";

    public const string Government = "government";

    public const string Pension = "pension";

    public const string Tax = "tax";

    public const string Other = "other";

    public const string BonusPayment = "bonus_payment";

    public const string CashManagementTransfer = "cash_management_transfer";

    public const string CardBulkClearing = "card_bulk_clearing";

    public const string CreditCardPayment = "credit_card_payment";

    public const string TradeSettlementPayment = "trade_settlement_payment";

    public const string DebitCardPayment = "debit_card_payment";

    public const string Dividend = "dividend";

    public const string DeliverAgainstPayment = "deliver_against_payment";

    public const string Epayment = "epayment";

    public const string FeeCollectionAndInterest = "fee_collection_and_interest";

    public const string FeeCollection = "fee_collection";

    public const string PersonToPersonPayment = "person_to_person_payment";

    public const string GovernmentPayment = "government_payment";

    public const string HedgingTransaction = "hedging_transaction";

    public const string IrrevocableCreditCardPayment = "irrevocable_credit_card_payment";

    public const string IrrevocableDebitCardPayment = "irrevocable_debit_card_payment";

    public const string IntraCompanyPayment = "intra_company_payment";

    public const string Interest = "interest";

    public const string LockboxTransactions = "lockbox_transactions";

    public const string Commercial = "commercial";

    public const string Consumer = "consumer";

    public const string OtherPayment = "other_payment";

    public const string PensionPayment = "pension_payment";

    public const string Represented = "represented";

    public const string ReimbursementReceivedCreditTransfer = "reimbursement_received_credit_transfer";

    public const string ReceiveAgainstPayment = "receive_against_payment";

    public const string SalaryPayment = "salary_payment";

    public const string Securities = "securities";

    public const string SocialSecurityBenefit = "social_security_benefit";

    public const string SupplierPayment = "supplier_payment";

    public const string TaxPayment = "tax_payment";

    public const string Trade = "trade";

    public const string TreasuryPayment = "treasury_payment";

    public const string ValueAddedTaxPayment = "value_added_tax_payment";

    public const string WithHolding = "with_holding";

    public const string CashManagementSweepAccount = "cash_management_sweep_account";

    public const string CashManagementTopAccount = "cash_management_top_account";

    public const string CashManagementZeroBalanceAccount = "cash_management_zero_balance_account";

    public const string CrossborderMiPayments = "crossborder_mi_payments";

    public const string ForeignCurrencyDomesticTransfer = "foreign_currency_domestic_transfer";

    public const string CashInPreCredit = "cash_in_pre_credit";

    public const string CashOutNotesCoins = "cash_out_notes_coins";

    public const string CarrierGuardedWholesaleValuables = "carrier_guarded_wholesale_valuables";
}
