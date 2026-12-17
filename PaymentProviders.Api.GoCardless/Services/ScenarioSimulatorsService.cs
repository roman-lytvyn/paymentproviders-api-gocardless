using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class ScenarioSimulatorsService
{
    private readonly GoCardlessTransport _transport;

    internal ScenarioSimulatorsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Runs the specific scenario simulator against the specific resource</summary>
    public Task<GoCardlessResponse<ScenarioSimulatorResponse>> RunAsync(string identity, ScenarioSimulatorRunRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ScenarioSimulatorsApi.Run(identity, GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));
}
