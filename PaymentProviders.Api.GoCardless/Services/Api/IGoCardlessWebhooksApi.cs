using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using Refit;

namespace PaymentProviders.Api.GoCardless.Services.Api;

internal interface IGoCardlessWebhooksApi
{
    [Get("/webhooks")]
    Task<ApiResponse<WebhookListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/webhooks/{identity}")]
    Task<ApiResponse<WebhookResponse>> Get(string identity, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/webhooks/{identity}/actions/retry")]
    Task<ApiResponse<WebhookResponse>> Retry(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
