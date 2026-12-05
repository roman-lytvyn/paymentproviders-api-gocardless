using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using Refit;

namespace PaymentProviders.Api.GoCardless.Services.Api;

internal interface IGoCardlessMandateImportsApi
{
    [Post("/mandate_imports")]
    Task<ApiResponse<MandateImportResponse>> Create([Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/mandate_imports/{identity}")]
    Task<ApiResponse<MandateImportResponse>> Get(string identity, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/mandate_imports/{identity}/actions/submit")]
    Task<ApiResponse<MandateImportResponse>> Submit(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/mandate_imports/{identity}/actions/cancel")]
    Task<ApiResponse<MandateImportResponse>> Cancel(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
