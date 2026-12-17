namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Unique identifier for the action.</summary>
public static class BillingRequestWithActionBillingRequestActionType
{
    public const string ChooseCurrency = "choose_currency";

    public const string CollectAmount = "collect_amount";

    public const string CollectCustomerDetails = "collect_customer_details";

    public const string CollectBankAccount = "collect_bank_account";

    public const string BankAuthorisation = "bank_authorisation";

    public const string ConfirmPayerDetails = "confirm_payer_details";

    public const string SelectInstitution = "select_institution";
}
