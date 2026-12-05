using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class BillingRequestTemplatesService
{
    private readonly GoCardlessTransport _transport;

    internal BillingRequestTemplatesService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of your Billing Request Templates.</summary>
    public Task<GoCardlessResponse<BillingRequestTemplateListResponse>> ListAsync(BillingRequestTemplatesListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestTemplatesApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<GoCardlessResponse<BillingRequestTemplateResponse>> CreateAsync(BillingRequestTemplateCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestTemplatesApi.Create(GoCardlessBody.Wrap("billing_request_templates", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetches a Billing Request Template</summary>
    public Task<GoCardlessResponse<BillingRequestTemplateResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestTemplatesApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Updates a Billing Request Template, which will affect all future Billing Requests created by this template.</summary>
    public Task<GoCardlessResponse<BillingRequestTemplateResponse>> UpdateAsync(string identity, BillingRequestTemplateUpdateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestTemplatesApi.Update(identity, GoCardlessBody.Wrap("billing_request_templates", request), _transport.Headers(requestOptions), cancellationToken));
}
