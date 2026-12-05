using System.Collections.Generic;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Optional query parameters of <c>FundsAvailability.CheckAsync</c>.</summary>
public class FundsAvailabilityCheckOptions
{
    /// <summary>The amount of the payment</summary>
    public string? Amount { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        GoCardlessQuery.From(null)
            .Add("amount", Amount)
            .Values;
}
