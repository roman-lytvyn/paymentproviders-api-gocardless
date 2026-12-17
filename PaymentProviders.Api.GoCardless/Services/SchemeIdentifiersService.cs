using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class SchemeIdentifiersService
{
    private readonly GoCardlessTransport _transport;

    internal SchemeIdentifiersService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of your scheme identifiers.</summary>
    public Task<GoCardlessResponse<SchemeIdentifierListResponse>> ListAsync(SchemeIdentifiersListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SchemeIdentifiersApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates a new scheme identifier. The scheme identifier status will be <c>pending</c> while GoCardless is processing the request. Once the scheme identifier is ready to be used the status will be updated to <c>active</c>. At this point, GoCardless will emit a scheme identifier activated event via webhook to notify you of this change. In Bacs, it will take up to five working days for a scheme identifier to become active. On other schemes, including SEPA, this happens instantly.</summary>
    public Task<GoCardlessResponse<SchemeIdentifierResponse>> CreateAsync(SchemeIdentifierCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SchemeIdentifiersApi.Create(GoCardlessBody.Wrap("scheme_identifiers", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieves the details of an existing scheme identifier.</summary>
    public Task<GoCardlessResponse<SchemeIdentifierResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SchemeIdentifiersApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));
}
