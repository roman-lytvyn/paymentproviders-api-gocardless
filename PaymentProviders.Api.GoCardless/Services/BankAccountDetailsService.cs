using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class BankAccountDetailsService
{
    private readonly GoCardlessTransport _transport;

    internal BankAccountDetailsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns bank account details in the flattened JSON Web Encryption format described in RFC 7516.</summary>
    public Task<GoCardlessResponse<BankAccountDetailResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAccountDetailsApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));
}
