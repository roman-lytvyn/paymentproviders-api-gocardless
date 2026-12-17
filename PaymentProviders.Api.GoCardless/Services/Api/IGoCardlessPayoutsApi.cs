using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using Refit;

namespace PaymentProviders.Api.GoCardless.Services.Api;

internal interface IGoCardlessPayoutsApi
{
    [Get("/payouts")]
    Task<ApiResponse<PayoutListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/payouts/{identity}")]
    Task<ApiResponse<PayoutResponse>> Get(string identity, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/payouts/{identity}")]
    Task<ApiResponse<PayoutResponse>> Update(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
