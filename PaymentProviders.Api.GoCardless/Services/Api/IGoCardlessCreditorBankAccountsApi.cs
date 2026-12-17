using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using Refit;

namespace PaymentProviders.Api.GoCardless.Services.Api;

internal interface IGoCardlessCreditorBankAccountsApi
{
    [Get("/creditor_bank_accounts")]
    Task<ApiResponse<CreditorBankAccountListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/creditor_bank_accounts")]
    Task<ApiResponse<CreditorBankAccountResponse>> Create([Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/creditor_bank_accounts/{identity}")]
    Task<ApiResponse<CreditorBankAccountResponse>> Get(string identity, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/creditor_bank_accounts/{identity}/actions/disable")]
    Task<ApiResponse<CreditorBankAccountResponse>> Disable(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
