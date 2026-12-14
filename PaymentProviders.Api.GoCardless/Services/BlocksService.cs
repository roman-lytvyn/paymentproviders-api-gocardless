using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class BlocksService
{
    private readonly GoCardlessTransport _transport;

    internal BlocksService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of your blocks.</summary>
    public Task<GoCardlessResponse<BlockListResponse>> ListAsync(BlocksListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BlocksApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates a new Block of a given type. By default it will be active.</summary>
    public Task<GoCardlessResponse<BlockResponse>> CreateAsync(BlockCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BlocksApi.Create(GoCardlessBody.Wrap("blocks", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieves the details of an existing block.</summary>
    public Task<GoCardlessResponse<BlockResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BlocksApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Disables a block so that it no longer will prevent mandate creation.</summary>
    public Task<GoCardlessResponse<BlockResponse>> DisableAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BlocksApi.Disable(identity, GoCardlessBody.Wrap("data", null), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Enables a previously disabled block so that it will prevent mandate creation</summary>
    public Task<GoCardlessResponse<BlockResponse>> EnableAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BlocksApi.Enable(identity, GoCardlessBody.Wrap("data", null), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates new blocks for a given reference. By default blocks will be active. Returns 201 if at least one block was created. Returns 200 if there were no new blocks created.</summary>
    public Task<GoCardlessResponse<BlockListResponse>> BlockByRefAsync(BlockBlockByRefRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BlocksApi.BlockByRef(GoCardlessBody.Wrap("blocks", request), _transport.Headers(requestOptions), cancellationToken));
}
