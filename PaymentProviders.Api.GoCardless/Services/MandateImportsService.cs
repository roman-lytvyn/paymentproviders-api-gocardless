using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class MandateImportsService
{
    private readonly GoCardlessTransport _transport;

    internal MandateImportsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Mandate imports are first created, before mandates are added one-at-a-time, so this endpoint merely signals the start of the import process. Once you've finished adding entries to an import, you should submit it.</summary>
    public Task<GoCardlessResponse<MandateImportResponse>> CreateAsync(MandateImportCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandateImportsApi.Create(GoCardlessBody.Wrap("mandate_imports", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Returns a single mandate import.</summary>
    public Task<GoCardlessResponse<MandateImportResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandateImportsApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Submits the mandate import, which allows it to be processed by a member of the GoCardless team. Once the import has been submitted, it can no longer have entries added to it.</summary>
    public Task<GoCardlessResponse<MandateImportResponse>> SubmitAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandateImportsApi.Submit(identity, GoCardlessBody.Wrap("data", null), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancels the mandate import, which aborts the import process and stops the mandates being set up in GoCardless. Once the import has been cancelled, it can no longer have entries added to it. Mandate imports which have already been submitted or processed cannot be cancelled.</summary>
    public Task<GoCardlessResponse<MandateImportResponse>> CancelAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandateImportsApi.Cancel(identity, GoCardlessBody.Wrap("data", null), _transport.Headers(requestOptions), cancellationToken));
}
