using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class PayoutsService
{
    private readonly GoCardlessTransport _transport;

    internal PayoutsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of your payouts.</summary>
    public Task<GoCardlessResponse<PayoutListResponse>> ListAsync(PayoutsListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieves the details of a single payout. For an example of how to reconcile the transactions in a payout, see this guide.</summary>
    public Task<GoCardlessResponse<PayoutResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Updates a payout object. This accepts only the metadata parameter.</summary>
    public Task<GoCardlessResponse<PayoutResponse>> UpdateAsync(string identity, PayoutUpdateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.Update(identity, GoCardlessBody.Wrap("payouts", request), _transport.Headers(requestOptions), cancellationToken));
}
