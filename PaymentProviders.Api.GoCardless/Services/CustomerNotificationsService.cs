using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class CustomerNotificationsService
{
    private readonly GoCardlessTransport _transport;

    internal CustomerNotificationsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>"Handling" a notification means that you have sent the notification yourself (and don't want GoCardless to send it). If the notification has already been actioned, or the deadline to notify has passed, this endpoint will return an <c>already_actioned</c> error and you should not take further action. This endpoint takes no additional parameters.</summary>
    public Task<GoCardlessResponse<CustomerNotificationResponse>> HandleAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerNotificationsApi.Handle(identity, GoCardlessBody.Wrap("data", null), _transport.Headers(requestOptions), cancellationToken));
}
