using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class InstitutionsService
{
    private readonly GoCardlessTransport _transport;

    internal InstitutionsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a list of supported institutions.</summary>
    public Task<GoCardlessResponse<InstitutionListResponse>> ListAsync(InstitutionsListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InstitutionsApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Returns all institutions valid for a Billing Request.</summary>
    public Task<GoCardlessResponse<InstitutionListResponse>> ListForBillingRequestAsync(string identity, InstitutionsListForBillingRequestOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InstitutionsApi.ListForBillingRequest(identity, GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
