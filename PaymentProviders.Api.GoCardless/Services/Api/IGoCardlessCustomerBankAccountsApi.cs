using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using Refit;

namespace PaymentProviders.Api.GoCardless.Services.Api;

internal interface IGoCardlessCustomerBankAccountsApi
{
    [Get("/customer_bank_accounts")]
    Task<ApiResponse<CustomerBankAccountListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/customer_bank_accounts")]
    Task<ApiResponse<CustomerBankAccountResponse>> Create([Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/customer_bank_accounts/{identity}")]
    Task<ApiResponse<CustomerBankAccountResponse>> Get(string identity, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/customer_bank_accounts/{identity}")]
    Task<ApiResponse<CustomerBankAccountResponse>> Update(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/customer_bank_accounts/{identity}/actions/disable")]
    Task<ApiResponse<CustomerBankAccountResponse>> Disable(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
