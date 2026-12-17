using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class FundsAvailabilityService
{
    private readonly GoCardlessTransport _transport;

    internal FundsAvailabilityService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Checks if the payer's current balance is sufficient to cover the amount the merchant wants to charge within the consent parameters defined on the mandate.</summary>
    public Task<GoCardlessResponse<FundsAvailabilityResponse>> CheckAsync(string identity, FundsAvailabilityCheckOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.FundsAvailabilityApi.Check(identity, GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
