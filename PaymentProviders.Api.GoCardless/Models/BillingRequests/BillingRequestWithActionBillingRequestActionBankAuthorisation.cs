using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Represents a billing request with action billing request action bank authorisation resource.</summary>
public class BillingRequestWithActionBillingRequestActionBankAuthorisation
{
    /// <summary>Which authorisation adapter will be used to power these authorisations (GoCardless internal use only)</summary>
    /// <seealso cref="BillingRequestWithActionBillingRequestActionBankAuthorisationAdapter"/>
    [JsonProperty("adapter")]
    public string? Adapter { get; set; }

    /// <summary>What type of bank authorisations are supported on this billing request</summary>
    /// <seealso cref="BillingRequestWithActionBillingRequestActionBankAuthorisationAuthorisationType"/>
    [JsonProperty("authorisation_type")]
    public string? AuthorisationType { get; set; }
}
