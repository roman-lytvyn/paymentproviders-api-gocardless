using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class BalancesService
{
    private readonly GoCardlessTransport _transport;

    internal BalancesService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of balances for a given creditor. This endpoint is rate limited to 60 requests per minute.</summary>
    public Task<GoCardlessResponse<BalanceListResponse>> ListAsync(BalancesListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BalancesApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
