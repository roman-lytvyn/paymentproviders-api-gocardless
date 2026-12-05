using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class BankAuthorisationsService
{
    private readonly GoCardlessTransport _transport;

    internal BankAuthorisationsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Create a Bank Authorisation.</summary>
    public Task<GoCardlessResponse<BankAuthorisationResponse>> CreateAsync(BankAuthorisationCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAuthorisationsApi.Create(GoCardlessBody.Wrap("bank_authorisations", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get a single bank authorisation.</summary>
    public Task<GoCardlessResponse<BankAuthorisationResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAuthorisationsApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));
}
