using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class OutboundPaymentsService
{
    private readonly GoCardlessTransport _transport;

    internal OutboundPaymentsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of outbound payments.</summary>
    public Task<GoCardlessResponse<OutboundPaymentListResponse>> ListAsync(OutboundPaymentsListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OutboundPaymentsApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<GoCardlessResponse<OutboundPaymentResponse>> CreateAsync(OutboundPaymentCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OutboundPaymentsApi.Create(GoCardlessBody.Wrap("outbound_payments", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates an outbound payment to your verified business bank account as the recipient.</summary>
    public Task<GoCardlessResponse<OutboundPaymentResponse>> WithdrawAsync(OutboundPaymentWithdrawRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OutboundPaymentsApi.Withdraw(GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancels an outbound payment. Only outbound payments with either <c>verifying</c>, <c>pending_approval</c>, or <c>scheduled</c> status can be cancelled. Once an outbound payment is <c>executing</c>, the money moving process has begun and cannot be reversed.</summary>
    public Task<GoCardlessResponse<OutboundPaymentResponse>> CancelAsync(string identity, OutboundPaymentCancelRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OutboundPaymentsApi.Cancel(identity, GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Approves an outbound payment. Only outbound payments with the "pending_approval" status can be approved.</summary>
    public Task<GoCardlessResponse<OutboundPaymentResponse>> ApproveAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OutboundPaymentsApi.Approve(identity, GoCardlessBody.Wrap("data", null), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetches an outbound_payment by ID</summary>
    public Task<GoCardlessResponse<OutboundPaymentResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OutboundPaymentsApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Updates an outbound payment object. This accepts only the metadata parameter.</summary>
    public Task<GoCardlessResponse<OutboundPaymentResponse>> UpdateAsync(string identity, OutboundPaymentUpdateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OutboundPaymentsApi.Update(identity, GoCardlessBody.Wrap("outbound_payments", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve aggregate statistics on outbound payments.</summary>
    public Task<GoCardlessResponse<OutboundPaymentResponse>> StatsAsync(GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OutboundPaymentsApi.Stats(_transport.Headers(requestOptions), cancellationToken));
}
