using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class SubscriptionsService
{
    private readonly GoCardlessTransport _transport;

    internal SubscriptionsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of your subscriptions. Please note if the subscriptions are related to customers who have been removed, they will not be shown in the response.</summary>
    public Task<GoCardlessResponse<SubscriptionListResponse>> ListAsync(SubscriptionsListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates a new subscription object</summary>
    public Task<GoCardlessResponse<SubscriptionResponse>> CreateAsync(SubscriptionCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Create(GoCardlessBody.Wrap("subscriptions", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieves the details of a single subscription.</summary>
    public Task<GoCardlessResponse<SubscriptionResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Updates a subscription object.</summary>
    public Task<GoCardlessResponse<SubscriptionResponse>> UpdateAsync(string identity, SubscriptionUpdateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Update(identity, GoCardlessBody.Wrap("subscriptions", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Pause a subscription object. No payments will be created until it is resumed.</summary>
    public Task<GoCardlessResponse<SubscriptionResponse>> PauseAsync(string identity, SubscriptionPauseRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Pause(identity, GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Resume a subscription object. Payments will start to be created again based on the subscriptions recurrence rules. The <c>charge_date</c> on the next payment will be the same as the subscriptions <c>earliest_charge_date_after_resume</c></summary>
    public Task<GoCardlessResponse<SubscriptionResponse>> ResumeAsync(string identity, SubscriptionResumeRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Resume(identity, GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Immediately cancels a subscription; no more payments will be created under it. Any metadata supplied to this endpoint will be stored on the payment cancellation event it causes.</summary>
    public Task<GoCardlessResponse<SubscriptionResponse>> CancelAsync(string identity, SubscriptionCancelRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Cancel(identity, GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));
}
