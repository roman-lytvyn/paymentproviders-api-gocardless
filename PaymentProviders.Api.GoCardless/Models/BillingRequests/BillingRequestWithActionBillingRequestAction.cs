using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request with action billing request action resource.</summary>
public class BillingRequestWithActionBillingRequestAction
{
    /// <summary>List of country codes supported for collecting bank account details, for the collect_bank_account action</summary>
    [JsonProperty("available_country_codes")]
    public List<string>? AvailableCountryCodes { get; set; }

    /// <summary>List of currencies the current mandate supports</summary>
    [JsonProperty("available_currencies")]
    public List<string>? AvailableCurrencies { get; set; }

    /// <summary>Describes the behaviour of bank authorisations, for the bank_authorisation action</summary>
    [JsonProperty("bank_authorisation")]
    public BillingRequestWithActionBillingRequestActionBankAuthorisation? BankAuthorisation { get; set; }

    /// <summary>Additional parameters to help complete the collect_customer_details action</summary>
    [JsonProperty("collect_customer_details")]
    public BillingRequestWithActionBillingRequestActionCollectCustomerDetails? CollectCustomerDetails { get; set; }

    /// <summary>Which other action types this action can complete.</summary>
    [JsonProperty("completes_actions")]
    public List<string>? CompletesActions { get; set; }

    /// <summary>Describes whether we inferred the institution from the provided bank account details. One of:</summary>
    /// <seealso cref="BillingRequestWithActionBillingRequestActionInstitutionGuessStatus"/>
    [JsonProperty("institution_guess_status")]
    public string? InstitutionGuessStatus { get; set; }

    /// <summary>Informs you whether the action is required to fulfil the billing request or not.</summary>
    [JsonProperty("required")]
    public bool? Required { get; set; }

    /// <summary>Requires completing these actions before this action can be completed.</summary>
    [JsonProperty("requires_actions")]
    public List<string>? RequiresActions { get; set; }

    /// <summary>Status of the action</summary>
    /// <seealso cref="BillingRequestWithActionBillingRequestActionStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Unique identifier for the action.</summary>
    /// <seealso cref="BillingRequestWithActionBillingRequestActionType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
