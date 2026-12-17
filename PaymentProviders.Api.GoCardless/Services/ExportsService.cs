using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class ExportsService
{
    private readonly GoCardlessTransport _transport;

    internal ExportsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a single export.</summary>
    public Task<GoCardlessResponse<ExportResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ExportsApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Returns a list of exports which are available for download.</summary>
    public Task<GoCardlessResponse<ExportListResponse>> ListAsync(ExportsListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ExportsApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
