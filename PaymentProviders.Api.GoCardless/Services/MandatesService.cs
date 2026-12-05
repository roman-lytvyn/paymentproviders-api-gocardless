using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class MandatesService
{
    private readonly GoCardlessTransport _transport;

    internal MandatesService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of your mandates.</summary>
    public Task<GoCardlessResponse<MandateListResponse>> ListAsync(MandatesListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates a new mandate object.</summary>
    public Task<GoCardlessResponse<MandateResponse>> CreateAsync(MandateCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.Create(GoCardlessBody.Wrap("mandates", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieves the details of an existing mandate.</summary>
    public Task<GoCardlessResponse<MandateResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Updates a mandate object. This accepts only the metadata parameter.</summary>
    public Task<GoCardlessResponse<MandateResponse>> UpdateAsync(string identity, MandateUpdateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.Update(identity, GoCardlessBody.Wrap("mandates", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Immediately cancels a mandate and all associated cancellable payments. Any metadata supplied to this endpoint will be stored on the mandate cancellation event it causes.</summary>
    public Task<GoCardlessResponse<MandateResponse>> CancelAsync(string identity, MandateCancelRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.Cancel(identity, GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Reinstates a cancelled or expired mandate to the banks. You will receive a <c>resubmission_requested</c> webhook, but after that reinstating the mandate follows the same process as its initial creation, so you will receive a <c>submitted</c> webhook, followed by a <c>reinstated</c> or <c>failed</c> webhook up to two working days later. Any metadata supplied to this endpoint will be stored on the <c>resubmission_requested</c> event it causes.</summary>
    public Task<GoCardlessResponse<MandateResponse>> ReinstateAsync(string identity, MandateReinstateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatesApi.Reinstate(identity, GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));
}
