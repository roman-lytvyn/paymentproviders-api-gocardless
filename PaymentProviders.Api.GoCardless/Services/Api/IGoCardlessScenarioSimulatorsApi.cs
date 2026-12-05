using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using Refit;

namespace PaymentProviders.Api.GoCardless.Services.Api;

internal interface IGoCardlessScenarioSimulatorsApi
{
    [Post("/scenario_simulators/{identity}/actions/run")]
    Task<ApiResponse<ScenarioSimulatorResponse>> Run(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
