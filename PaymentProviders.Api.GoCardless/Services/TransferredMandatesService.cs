using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class TransferredMandatesService
{
    private readonly GoCardlessTransport _transport;

    internal TransferredMandatesService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns new customer bank details for a mandate that's been recently transferred</summary>
    public Task<GoCardlessResponse<TransferredMandateResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransferredMandatesApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));
}
