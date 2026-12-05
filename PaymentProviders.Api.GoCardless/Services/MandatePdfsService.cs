using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class MandatePdfsService
{
    private readonly GoCardlessTransport _transport;

    internal MandatePdfsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Generates a PDF mandate and returns its temporary URL.</summary>
    public Task<GoCardlessResponse<MandatePdfResponse>> CreateAsync(MandatePdfCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MandatePdfsApi.Create(GoCardlessBody.Wrap("mandate_pdfs", request), _transport.Headers(requestOptions), cancellationToken));
}
