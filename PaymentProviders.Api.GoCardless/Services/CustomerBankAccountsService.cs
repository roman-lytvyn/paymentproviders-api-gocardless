using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class CustomerBankAccountsService
{
    private readonly GoCardlessTransport _transport;

    internal CustomerBankAccountsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of your bank accounts.</summary>
    public Task<GoCardlessResponse<CustomerBankAccountListResponse>> ListAsync(CustomerBankAccountsListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerBankAccountsApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates a new customer bank account object.</summary>
    public Task<GoCardlessResponse<CustomerBankAccountResponse>> CreateAsync(CustomerBankAccountCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerBankAccountsApi.Create(GoCardlessBody.Wrap("customer_bank_accounts", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieves the details of an existing bank account.</summary>
    public Task<GoCardlessResponse<CustomerBankAccountResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerBankAccountsApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Updates a customer bank account object. Only the metadata parameter is allowed.</summary>
    public Task<GoCardlessResponse<CustomerBankAccountResponse>> UpdateAsync(string identity, CustomerBankAccountUpdateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerBankAccountsApi.Update(identity, GoCardlessBody.Wrap("customer_bank_accounts", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Immediately cancels all associated mandates and cancellable payments.</summary>
    public Task<GoCardlessResponse<CustomerBankAccountResponse>> DisableAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerBankAccountsApi.Disable(identity, GoCardlessBody.Wrap("data", null), _transport.Headers(requestOptions), cancellationToken));
}
