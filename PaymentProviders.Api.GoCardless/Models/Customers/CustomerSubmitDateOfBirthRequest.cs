using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Submits the date of birth of a customer, in response to a <c>request_for_information_required</c> event. Only available to organisations enabled for this by GoCardless, and only with an API key. Returns the customer. Submitting again when a date of birth is already held for the customer also returns 200 and changes nothing, so the event can be handled idempotently.</summary>
public class CustomerSubmitDateOfBirthRequest
{
    /// <summary>Customer's date of birth, in ISO 8601 format (YYYY-MM-DD).</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }
}
