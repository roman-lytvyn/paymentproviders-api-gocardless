using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class PaymentAccountsService
{
    private readonly GoCardlessTransport _transport;

    internal PaymentAccountsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Retrieves the details of an existing payment account.</summary>
    public Task<GoCardlessResponse<PaymentAccountResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentAccountsApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Returns a cursor-paginated list of your payment accounts.</summary>
    public Task<GoCardlessResponse<PaymentAccountListResponse>> ListAsync(PaymentAccountsListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentAccountsApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
