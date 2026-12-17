using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using Refit;

namespace PaymentProviders.Api.GoCardless.Services.Api;

internal interface IGoCardlessBankAccountHolderVerificationsApi
{
    [Post("/bank_account_holder_verifications")]
    Task<ApiResponse<BankAccountHolderVerificationResponse>> Create([Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/bank_account_holder_verifications/{identity}")]
    Task<ApiResponse<BankAccountHolderVerificationResponse>> Get(string identity, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
