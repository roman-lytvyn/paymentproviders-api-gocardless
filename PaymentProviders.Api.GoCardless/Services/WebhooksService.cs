using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class WebhooksService
{
    private readonly GoCardlessTransport _transport;

    internal WebhooksService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of your webhooks.</summary>
    public Task<GoCardlessResponse<WebhookListResponse>> ListAsync(WebhooksListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieves the details of an existing webhook.</summary>
    public Task<GoCardlessResponse<WebhookResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Requests for a previous webhook to be sent again</summary>
    public Task<GoCardlessResponse<WebhookResponse>> RetryAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.Retry(identity, GoCardlessBody.Wrap("data", null), _transport.Headers(requestOptions), cancellationToken));
}
