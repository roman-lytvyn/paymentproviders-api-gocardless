using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class PayerThemesService
{
    private readonly GoCardlessTransport _transport;

    internal PayerThemesService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Creates a new payer theme associated with a creditor. If a creditor already has payer themes, this will update the existing payer theme linked to the creditor.</summary>
    public Task<GoCardlessResponse<PayerThemeResponse>> CreateForCreditorAsync(PayerThemeCreateForCreditorRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayerThemesApi.CreateForCreditor(GoCardlessBody.Wrap("payer_themes", request), _transport.Headers(requestOptions), cancellationToken));
}
