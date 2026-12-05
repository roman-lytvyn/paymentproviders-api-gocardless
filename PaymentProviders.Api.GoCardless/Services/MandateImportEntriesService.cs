using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class MandateImportEntriesService
{
    private readonly GoCardlessTransport _transport;

    internal MandateImportEntriesService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>For an existing mandate import, this endpoint lists all of the entries attached.</summary>
    public Task<GoCardlessResponse<MandateImportEntryListResponse>> ListAsync(MandateImportEntriesListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandateImportEntriesApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>For an existing mandate import, this endpoint can be used to add individual mandates to be imported into GoCardless.</summary>
    public Task<GoCardlessResponse<MandateImportEntryResponse>> CreateAsync(MandateImportEntryCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandateImportEntriesApi.Create(GoCardlessBody.Wrap("mandate_import_entries", request), _transport.Headers(requestOptions), cancellationToken));
}
