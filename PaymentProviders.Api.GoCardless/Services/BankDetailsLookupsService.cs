using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class BankDetailsLookupsService
{
    private readonly GoCardlessTransport _transport;

    internal BankDetailsLookupsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Performs a bank details lookup. As part of the lookup, a modulus check and reachability check are performed.</summary>
    public Task<GoCardlessResponse<BankDetailsLookupResponse>> CreateAsync(BankDetailsLookupCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankDetailsLookupsApi.Create(GoCardlessBody.Wrap("bank_details_lookups", request), _transport.Headers(requestOptions), cancellationToken));
}
