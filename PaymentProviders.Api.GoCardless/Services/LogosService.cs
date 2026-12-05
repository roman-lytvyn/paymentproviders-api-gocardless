using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class LogosService
{
    private readonly GoCardlessTransport _transport;

    internal LogosService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Creates a new logo associated with a creditor. If a creditor already has a logo, this will update the existing logo linked to the creditor.</summary>
    public Task<GoCardlessResponse<LogoResponse>> CreateForCreditorAsync(LogoCreateForCreditorRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LogosApi.CreateForCreditor(GoCardlessBody.Wrap("logos", request), _transport.Headers(requestOptions), cancellationToken));
}
