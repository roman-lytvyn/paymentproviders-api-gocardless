using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Action payloads</summary>
public class BillingRequestWithActionCreateWithActionsRequestActions
{
    /// <summary>URL for an oauth flow that will allow the user to authorise the payment</summary>
    [JsonProperty("bank_authorisation_redirect_uri")]
    public string? BankAuthorisationRedirectUri { get; set; }

    [JsonProperty("collect_bank_account")]
    public BillingRequestWithActionCreateWithActionsRequestActionsCollectBankAccount? CollectBankAccount { get; set; }

    [JsonProperty("collect_customer_details")]
    public BillingRequestWithActionCreateWithActionsRequestActionsCollectCustomerDetails? CollectCustomerDetails { get; set; }

    [JsonProperty("confirm_payer_details")]
    public BillingRequestWithActionCreateWithActionsRequestActionsConfirmPayerDetails? ConfirmPayerDetails { get; set; }

    /// <summary>Create a bank authorisation object as part of this request</summary>
    [JsonProperty("create_bank_authorisation")]
    public bool? CreateBankAuthorisation { get; set; }

    [JsonProperty("select_institution")]
    public BillingRequestWithActionCreateWithActionsRequestActionsSelectInstitution? SelectInstitution { get; set; }
}
