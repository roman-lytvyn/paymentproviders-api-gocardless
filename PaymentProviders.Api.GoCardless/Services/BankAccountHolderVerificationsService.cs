using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class BankAccountHolderVerificationsService
{
    private readonly GoCardlessTransport _transport;

    internal BankAccountHolderVerificationsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Verify the account holder of the bank account. A complete verification can be attached when creating an outbound payment. This endpoint allows partner merchants to create Confirmation of Payee checks on customer bank accounts before sending outbound payments.</summary>
    public Task<GoCardlessResponse<BankAccountHolderVerificationResponse>> CreateAsync(BankAccountHolderVerificationCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAccountHolderVerificationsApi.Create(GoCardlessBody.Wrap("bank_account_holder_verifications", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetches a bank account holder verification by ID.</summary>
    public Task<GoCardlessResponse<BankAccountHolderVerificationResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAccountHolderVerificationsApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));
}
