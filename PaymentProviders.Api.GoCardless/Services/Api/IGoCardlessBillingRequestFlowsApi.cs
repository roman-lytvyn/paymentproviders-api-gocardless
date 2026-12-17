using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using Refit;

namespace PaymentProviders.Api.GoCardless.Services.Api;

internal interface IGoCardlessBillingRequestFlowsApi
{
    [Post("/billing_request_flows")]
    Task<ApiResponse<BillingRequestFlowResponse>> Create([Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/billing_request_flows/{identity}/actions/initialise")]
    Task<ApiResponse<BillingRequestFlowResponse>> Initialise(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
