using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request flow resource.</summary>
public class BillingRequestFlow
{
    /// <summary>URL for a GC-controlled flow which will allow the payer to fulfil the billing request</summary>
    [JsonProperty("authorisation_url")]
    public string? AuthorisationUrl { get; set; }

    /// <summary>(Experimental feature) Fulfil the Billing Request on completion of the flow (true by default). Disabling the auto_fulfil is not allowed currently.</summary>
    [JsonProperty("auto_fulfil")]
    public bool? AutoFulfil { get; set; }

    /// <summary>Timestamp when the flow was created</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Identifies whether a Billing Request belongs to a specific customer</summary>
    [JsonProperty("customer_details_captured")]
    public bool? CustomerDetailsCaptured { get; set; }

    /// <summary>URL that the payer can be taken to if there isn't a way to progress ahead in flow, for example if the customer searches for a bank that doesn't exist or isn't supported on the scheme.</summary>
    [JsonProperty("exit_uri")]
    public string? ExitUri { get; set; }

    /// <summary>Timestamp when the flow will expire. Each flow currently lasts for 7 days.</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>Unique identifier, beginning with "BRF".</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Sets the default language of the Billing Request Flow and the customer. ISO 639-1 code.</summary>
    [JsonProperty("language")]
    public string? Language { get; set; }

    /// <summary>Resources linked to this BillingRequestFlow.</summary>
    [JsonProperty("links")]
    public BillingRequestFlowLinks? Links { get; set; }

    /// <summary>If true, the payer will not be able to change their bank account within the flow. If the bank_account details are collected as part of bank_authorisation then GC will set this value to true mid flow.</summary>
    [JsonProperty("lock_bank_account")]
    public bool? LockBankAccount { get; set; }

    /// <summary>If true, the payer will not be able to change their currency/scheme manually within the flow. Note that this only applies to the mandate only flows - currency/scheme can never be changed when there is a specified subscription or payment.</summary>
    [JsonProperty("lock_currency")]
    public bool? LockCurrency { get; set; }

    /// <summary>If true, the payer will not be able to edit their customer details within the flow. If the customer details are collected as part of bank_authorisation then GC will set this value to true mid flow.</summary>
    [JsonProperty("lock_customer_details")]
    public bool? LockCustomerDetails { get; set; }

    /// <summary>Bank account information used to prefill the payment page so your customer doesn't have to re-type details you already hold about them. It will be stored unvalidated and the customer will be able to review and amend it before completing the form.</summary>
    [JsonProperty("prefilled_bank_account")]
    public BillingRequestFlowPrefilledBankAccount? PrefilledBankAccount { get; set; }

    /// <summary>Customer information used to prefill the payment page so your customer doesn't have to re-type details you already hold about them. It will be stored unvalidated and the customer will be able to review and amend it before completing the form.</summary>
    [JsonProperty("prefilled_customer")]
    public BillingRequestFlowPrefilledCustomer? PrefilledCustomer { get; set; }

    /// <summary>URL that the payer can be redirected to after completing the request flow.</summary>
    [JsonProperty("redirect_uri")]
    public string? RedirectUri { get; set; }

    /// <summary>Session token populated when responding to the initialise action</summary>
    [JsonProperty("session_token")]
    public string? SessionToken { get; set; }

    /// <summary>If true, the payer will be able to see redirect action buttons on Thank You page. These action buttons will provide a way to connect back to the billing request flow app if opened within a mobile app. For successful flow, the button will take the payer back the billing request flow where they will see the success screen. For failure, button will take the payer to url being provided against exit_uri field.</summary>
    [JsonProperty("show_redirect_buttons")]
    public bool? ShowRedirectButtons { get; set; }

    /// <summary>If true, the payer will be able to see a redirect action button on the Success page. This action button will provide a way to redirect the payer to the given redirect_uri. This functionality is helpful when merchants do not want payers to be automatically redirected or on Android devices, where automatic redirections are not possible.</summary>
    [JsonProperty("show_success_redirect_button")]
    public bool? ShowSuccessRedirectButton { get; set; }

    /// <summary>If true, the payer will not be redirected to the success screen after completing the flow. A redirect_uri needs to be provided for this parameter to be taken into account.</summary>
    [JsonProperty("skip_success_screen")]
    public bool? SkipSuccessScreen { get; set; }
}
