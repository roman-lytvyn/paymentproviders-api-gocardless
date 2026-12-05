using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class PaymentsService
{
    private readonly GoCardlessTransport _transport;

    internal PaymentsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of your payments.</summary>
    public Task<GoCardlessResponse<PaymentListResponse>> ListAsync(PaymentsListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates a new payment object.</summary>
    public Task<GoCardlessResponse<PaymentResponse>> CreateAsync(PaymentCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Create(GoCardlessBody.Wrap("payments", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieves the details of a single existing payment.</summary>
    public Task<GoCardlessResponse<PaymentResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Updates a payment object. This accepts only the metadata parameter.</summary>
    public Task<GoCardlessResponse<PaymentResponse>> UpdateAsync(string identity, PaymentUpdateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Update(identity, GoCardlessBody.Wrap("payments", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancels the payment if it has not already been submitted to the banks. Any metadata supplied to this endpoint will be stored on the payment cancellation event it causes.</summary>
    public Task<GoCardlessResponse<PaymentResponse>> CancelAsync(string identity, PaymentCancelRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Cancel(identity, GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retries a failed payment if the underlying mandate is active. You will receive a <c>resubmission_requested</c> webhook, but after that retrying the payment follows the same process as its initial creation, so you will receive a <c>submitted</c> webhook, followed by a <c>confirmed</c> or <c>failed</c> event. Any metadata supplied to this endpoint will be stored against the payment submission event it causes.</summary>
    public Task<GoCardlessResponse<PaymentResponse>> RetryAsync(string identity, PaymentRetryRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Retry(identity, GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));
}
