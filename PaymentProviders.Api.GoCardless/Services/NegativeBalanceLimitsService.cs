using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class NegativeBalanceLimitsService
{
    private readonly GoCardlessTransport _transport;

    internal NegativeBalanceLimitsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of negative balance limits.</summary>
    public Task<GoCardlessResponse<NegativeBalanceLimitListResponse>> ListAsync(NegativeBalanceLimitsListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.NegativeBalanceLimitsApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
