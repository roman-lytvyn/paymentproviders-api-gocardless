using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class CurrencyExchangeRatesService
{
    private readonly GoCardlessTransport _transport;

    internal CurrencyExchangeRatesService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of all exchange rates.</summary>
    public Task<GoCardlessResponse<CurrencyExchangeRateListResponse>> ListAsync(CurrencyExchangeRatesListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CurrencyExchangeRatesApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
