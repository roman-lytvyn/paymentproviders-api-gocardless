using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class CreditorsService
{
    private readonly GoCardlessTransport _transport;

    internal CreditorsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of your creditors.</summary>
    public Task<GoCardlessResponse<CreditorListResponse>> ListAsync(CreditorsListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditorsApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates a new creditor.</summary>
    public Task<GoCardlessResponse<CreditorResponse>> CreateAsync(CreditorCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditorsApi.Create(GoCardlessBody.Wrap("creditors", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieves the details of an existing creditor.</summary>
    public Task<GoCardlessResponse<CreditorResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditorsApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Updates a creditor object. Supports all of the fields supported when creating a creditor.</summary>
    public Task<GoCardlessResponse<CreditorResponse>> UpdateAsync(string identity, CreditorUpdateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditorsApi.Update(identity, GoCardlessBody.Wrap("creditors", request), _transport.Headers(requestOptions), cancellationToken));
}
