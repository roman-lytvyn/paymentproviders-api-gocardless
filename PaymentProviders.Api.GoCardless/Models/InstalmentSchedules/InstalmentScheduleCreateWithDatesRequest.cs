using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Creates a new instalment schedule object, along with the associated payments. This API is recommended if you know the specific dates you wish to charge. Otherwise, please check out the scheduling version.</summary>
public class InstalmentScheduleCreateWithDatesRequest
{
    /// <summary>The amount to be deducted from each payment as an app fee, to be paid to the partner integration which created the subscription, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR).</summary>
    [JsonProperty("app_fee")]
    public long? AppFee { get; set; }

    /// <summary>ISO 4217 currency code. Currently "AUD", "CAD", "DKK", "EUR", "GBP", "NZD", "SEK" and "USD" are supported.</summary>
    /// <seealso cref="InstalmentScheduleCreateWithDatesRequestCurrency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>An explicit array of instalment payments, each specifying at least an <c>amount</c> and <c>charge_date</c>. See create (with dates)</summary>
    [JsonProperty("instalments")]
    public List<InstalmentScheduleCreateWithDatesRequestInstalmentsItem>? Instalments { get; set; }

    /// <summary>Linked resources.</summary>
    [JsonProperty("links")]
    public InstalmentScheduleCreateWithDatesRequestLinks? Links { get; set; }

    /// <summary>Key-value store of custom data. Up to 3 keys are permitted, with key names up to 50 characters and values up to 500 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Name of the instalment schedule, up to 100 chars. This name will also be copied to the payments of the instalment schedule if you use schedule-based creation.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>An optional reference that will appear on your customer's bank statement. The character limit for this reference is dependent on the scheme. ACH 10 characters Autogiro 11 characters Bacs 10 characters BECS 30 characters BECS NZ 12 characters Betalingsservice 30 characters Faster Payments 18 characters PAD scheme doesn't offer references PayTo 18 characters SEPA 140 characters Note that this reference must be unique (for each merchant) for the BECS scheme as it is a scheme requirement. Restricted: You can only specify a payment reference for Bacs payments (that is, when collecting from the UK) if you're on the GoCardless Plus, Pro or Enterprise packages. Restricted: You can not specify a payment reference for Faster Payments.</summary>
    [JsonProperty("payment_reference")]
    public string? PaymentReference { get; set; }

    /// <summary>On failure, automatically retry payments using intelligent retries. Default is <c>false</c>. Important: To be able to use intelligent retries, Success+ needs to be enabled in GoCardless dashboard.</summary>
    [JsonProperty("retry_if_possible")]
    public bool? RetryIfPossible { get; set; }

    /// <summary>The total amount of the instalment schedule, defined as the sum of all individual payments, in the lowest denomination for the currency (e.g. pence in GBP, cents in EUR). If the requested payment amounts do not sum up correctly, a validation error will be returned.</summary>
    [JsonProperty("total_amount")]
    public long? TotalAmount { get; set; }
}
