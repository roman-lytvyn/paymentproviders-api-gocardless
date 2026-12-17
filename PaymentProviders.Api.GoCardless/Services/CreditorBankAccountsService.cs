using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class CreditorBankAccountsService
{
    private readonly GoCardlessTransport _transport;

    internal CreditorBankAccountsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of your creditor bank accounts.</summary>
    public Task<GoCardlessResponse<CreditorBankAccountListResponse>> ListAsync(CreditorBankAccountsListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditorBankAccountsApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates a new creditor bank account object.</summary>
    public Task<GoCardlessResponse<CreditorBankAccountResponse>> CreateAsync(CreditorBankAccountCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditorBankAccountsApi.Create(GoCardlessBody.Wrap("creditor_bank_accounts", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieves the details of an existing creditor bank account.</summary>
    public Task<GoCardlessResponse<CreditorBankAccountResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditorBankAccountsApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Immediately disables the bank account, no money can be paid out to a disabled account.</summary>
    public Task<GoCardlessResponse<CreditorBankAccountResponse>> DisableAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditorBankAccountsApi.Disable(identity, GoCardlessBody.Wrap("data", null), _transport.Headers(requestOptions), cancellationToken));
}
