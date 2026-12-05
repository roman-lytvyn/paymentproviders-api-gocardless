using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using Refit;

namespace PaymentProviders.Api.GoCardless.Services.Api;

internal interface IGoCardlessPaymentAccountTransactionsApi
{
    [Get("/payment_account_transactions/{identity}")]
    Task<ApiResponse<PaymentAccountTransactionResponse>> Get(string identity, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/payment_accounts/{identity}/transactions")]
    Task<ApiResponse<PaymentAccountTransactionListResponse>> List(string identity, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
