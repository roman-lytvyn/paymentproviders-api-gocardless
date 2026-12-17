using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class PaymentAccountTransactionsService
{
    private readonly GoCardlessTransport _transport;

    internal PaymentAccountTransactionsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Retrieves the details of an existing payment account transaction.</summary>
    public Task<GoCardlessResponse<PaymentAccountTransactionResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentAccountTransactionsApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List transactions for a given payment account.</summary>
    public Task<GoCardlessResponse<PaymentAccountTransactionListResponse>> ListAsync(string identity, PaymentAccountTransactionsListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentAccountTransactionsApi.List(identity, GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
