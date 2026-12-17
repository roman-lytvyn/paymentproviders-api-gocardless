using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class OutboundPaymentImportsService
{
    private readonly GoCardlessTransport _transport;

    internal OutboundPaymentImportsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of your outbound payment imports.</summary>
    public Task<GoCardlessResponse<OutboundPaymentImportListResponse>> ListAsync(OutboundPaymentImportsListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OutboundPaymentImportsApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<GoCardlessResponse<OutboundPaymentImportResponse>> CreateAsync(OutboundPaymentImportCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OutboundPaymentImportsApi.Create(GoCardlessBody.Wrap("outbound_payment_imports", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Returns a single outbound payment import.</summary>
    public Task<GoCardlessResponse<OutboundPaymentImportResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OutboundPaymentImportsApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));
}
