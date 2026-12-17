using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class VerificationDetailsService
{
    private readonly GoCardlessTransport _transport;

    internal VerificationDetailsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a list of verification details belonging to a creditor.</summary>
    public Task<GoCardlessResponse<VerificationDetailListResponse>> ListAsync(VerificationDetailsListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VerificationDetailsApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates a new verification detail</summary>
    public Task<GoCardlessResponse<VerificationDetailResponse>> CreateAsync(VerificationDetailCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VerificationDetailsApi.Create(GoCardlessBody.Wrap("verification_details", request), _transport.Headers(requestOptions), cancellationToken));
}
