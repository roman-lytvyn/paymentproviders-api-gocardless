using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using Refit;

namespace PaymentProviders.Api.GoCardless.Services.Api;

internal interface IGoCardlessCreditorsApi
{
    [Get("/creditors")]
    Task<ApiResponse<CreditorListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/creditors")]
    Task<ApiResponse<CreditorResponse>> Create([Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/creditors/{identity}")]
    Task<ApiResponse<CreditorResponse>> Get(string identity, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/creditors/{identity}")]
    Task<ApiResponse<CreditorResponse>> Update(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
