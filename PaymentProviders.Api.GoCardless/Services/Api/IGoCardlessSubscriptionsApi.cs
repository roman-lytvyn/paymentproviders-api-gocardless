using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using Refit;

namespace PaymentProviders.Api.GoCardless.Services.Api;

internal interface IGoCardlessSubscriptionsApi
{
    [Get("/subscriptions")]
    Task<ApiResponse<SubscriptionListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/subscriptions")]
    Task<ApiResponse<SubscriptionResponse>> Create([Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/subscriptions/{identity}")]
    Task<ApiResponse<SubscriptionResponse>> Get(string identity, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/subscriptions/{identity}")]
    Task<ApiResponse<SubscriptionResponse>> Update(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/subscriptions/{identity}/actions/pause")]
    Task<ApiResponse<SubscriptionResponse>> Pause(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/subscriptions/{identity}/actions/resume")]
    Task<ApiResponse<SubscriptionResponse>> Resume(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/subscriptions/{identity}/actions/cancel")]
    Task<ApiResponse<SubscriptionResponse>> Cancel(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
