using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class BillingRequestFlowsService
{
    private readonly GoCardlessTransport _transport;

    internal BillingRequestFlowsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Creates a new billing request flow.</summary>
    public Task<GoCardlessResponse<BillingRequestFlowResponse>> CreateAsync(BillingRequestFlowCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestFlowsApi.Create(GoCardlessBody.Wrap("billing_request_flows", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Returns the flow having generated a fresh session token which can be used to power integrations that manipulate the flow.</summary>
    public Task<GoCardlessResponse<BillingRequestFlowResponse>> InitialiseAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestFlowsApi.Initialise(identity, GoCardlessBody.Wrap("data", null), _transport.Headers(requestOptions), cancellationToken));
}
