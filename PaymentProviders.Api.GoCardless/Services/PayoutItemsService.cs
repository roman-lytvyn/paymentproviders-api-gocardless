using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class PayoutItemsService
{
    private readonly GoCardlessTransport _transport;

    internal PayoutItemsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of items in the payout.</summary>
    public Task<GoCardlessResponse<PayoutItemListResponse>> ListAsync(PayoutItemsListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutItemsApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
