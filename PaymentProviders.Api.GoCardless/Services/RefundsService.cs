using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class RefundsService
{
    private readonly GoCardlessTransport _transport;

    internal RefundsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of your refunds.</summary>
    public Task<GoCardlessResponse<RefundListResponse>> ListAsync(RefundsListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates a new refund object.</summary>
    public Task<GoCardlessResponse<RefundResponse>> CreateAsync(RefundCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Create(GoCardlessBody.Wrap("refunds", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieves all details for a single refund</summary>
    public Task<GoCardlessResponse<RefundResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Updates a refund object.</summary>
    public Task<GoCardlessResponse<RefundResponse>> UpdateAsync(string identity, RefundUpdateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Update(identity, GoCardlessBody.Wrap("refunds", request), _transport.Headers(requestOptions), cancellationToken));
}
