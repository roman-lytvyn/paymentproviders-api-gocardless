using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class TaxRatesService
{
    private readonly GoCardlessTransport _transport;

    internal TaxRatesService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of all tax rates.</summary>
    public Task<GoCardlessResponse<TaxRateListResponse>> ListAsync(TaxRatesListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TaxRatesApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieves the details of a tax rate.</summary>
    public Task<GoCardlessResponse<TaxRateResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TaxRatesApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));
}
