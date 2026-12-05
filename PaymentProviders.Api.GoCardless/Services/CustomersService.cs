using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class CustomersService
{
    private readonly GoCardlessTransport _transport;

    internal CustomersService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of your customers.</summary>
    public Task<GoCardlessResponse<CustomerListResponse>> ListAsync(CustomersListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates a new customer object.</summary>
    public Task<GoCardlessResponse<CustomerResponse>> CreateAsync(CustomerCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Create(GoCardlessBody.Wrap("customers", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieves the details of an existing customer.</summary>
    public Task<GoCardlessResponse<CustomerResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Updates a customer object. Supports all of the fields supported when creating a customer.</summary>
    public Task<GoCardlessResponse<CustomerResponse>> UpdateAsync(string identity, CustomerUpdateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Update(identity, GoCardlessBody.Wrap("customers", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Removed customers will not appear in search results or lists of customers (in our API or exports), and it will not be possible to load an individually removed customer by ID.</summary>
    public Task<GoCardlessResponse<CustomerResponse>> RemoveAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Remove(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Submits the date of birth of a customer, in response to a <c>request_for_information_required</c> event. Only available to organisations enabled for this by GoCardless, and only with an API key. Returns the customer. Submitting again when a date of birth is already held for the customer also returns 200 and changes nothing, so the event can be handled idempotently.</summary>
    public Task<GoCardlessResponse<CustomerResponse>> SubmitDateOfBirthAsync(string identity, CustomerSubmitDateOfBirthRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.SubmitDateOfBirth(identity, GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));
}
