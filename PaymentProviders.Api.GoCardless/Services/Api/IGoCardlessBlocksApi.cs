using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using Refit;

namespace PaymentProviders.Api.GoCardless.Services.Api;

internal interface IGoCardlessBlocksApi
{
    [Get("/blocks")]
    Task<ApiResponse<BlockListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/blocks")]
    Task<ApiResponse<BlockResponse>> Create([Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/blocks/{identity}")]
    Task<ApiResponse<BlockResponse>> Get(string identity, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/blocks/{identity}/actions/disable")]
    Task<ApiResponse<BlockResponse>> Disable(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/blocks/{identity}/actions/enable")]
    Task<ApiResponse<BlockResponse>> Enable(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/blocks/block_by_ref")]
    Task<ApiResponse<BlockListResponse>> BlockByRef([Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
