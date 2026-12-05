namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Which authorisation adapter will be used to power these authorisations (GoCardless internal use only)</summary>
public static class BillingRequestWithActionBillingRequestActionBankAuthorisationAdapter
{
    public const string OpenBankingGatewayPis = "open_banking_gateway_pis";

    public const string OpenBankingGatewayAis = "open_banking_gateway_ais";

    public const string BankidAis = "bankid_ais";

    public const string BankPayRecurring = "bank_pay_recurring";

    public const string Ais = "ais";
}
