using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using Refit;

namespace PaymentProviders.Api.GoCardless.Services.Api;

internal interface IGoCardlessBillingRequestsApi
{
    [Get("/billing_requests")]
    Task<ApiResponse<BillingRequestListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/billing_requests")]
    Task<ApiResponse<BillingRequestResponse>> Create([Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/billing_requests/{identity}/actions/collect_customer_details")]
    Task<ApiResponse<BillingRequestResponse>> CollectCustomerDetails(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/billing_requests/{identity}/actions/collect_bank_account")]
    Task<ApiResponse<BillingRequestResponse>> CollectBankAccount(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/billing_requests/{identity}/actions/confirm_payer_details")]
    Task<ApiResponse<BillingRequestResponse>> ConfirmPayerDetails(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/billing_requests/{identity}/actions/fulfil")]
    Task<ApiResponse<BillingRequestResponse>> Fulfil(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/billing_requests/{identity}/actions/cancel")]
    Task<ApiResponse<BillingRequestResponse>> Cancel(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/billing_requests/{identity}")]
    Task<ApiResponse<BillingRequestResponse>> Get(string identity, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/billing_requests/{identity}/actions/notify")]
    Task<ApiResponse<BillingRequestResponse>> Notify(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/billing_requests/{identity}/actions/fallback")]
    Task<ApiResponse<BillingRequestResponse>> Fallback(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/billing_requests/{identity}/actions/choose_currency")]
    Task<ApiResponse<BillingRequestResponse>> ChooseCurrency(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/billing_requests/{identity}/actions/select_institution")]
    Task<ApiResponse<BillingRequestResponse>> SelectInstitution(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/billing_requests/create_with_actions")]
    Task<ApiResponse<BillingRequestWithActionResponse>> CreateWithActions([Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
