using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class OutboundPaymentImportEntriesService
{
    private readonly GoCardlessTransport _transport;

    internal OutboundPaymentImportEntriesService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of the entries for a given outbound payment import.</summary>
    public Task<GoCardlessResponse<OutboundPaymentImportEntryListResponse>> ListAsync(OutboundPaymentImportEntriesListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OutboundPaymentImportEntriesApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
