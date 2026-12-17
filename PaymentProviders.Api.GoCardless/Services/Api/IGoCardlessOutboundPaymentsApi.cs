using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using Refit;

namespace PaymentProviders.Api.GoCardless.Services.Api;

internal interface IGoCardlessOutboundPaymentsApi
{
    [Get("/outbound_payments")]
    Task<ApiResponse<OutboundPaymentListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/outbound_payments")]
    Task<ApiResponse<OutboundPaymentResponse>> Create([Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/outbound_payments/withdrawal")]
    Task<ApiResponse<OutboundPaymentResponse>> Withdraw([Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/outbound_payments/{identity}/actions/cancel")]
    Task<ApiResponse<OutboundPaymentResponse>> Cancel(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/outbound_payments/{identity}/actions/approve")]
    Task<ApiResponse<OutboundPaymentResponse>> Approve(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/outbound_payments/{identity}")]
    Task<ApiResponse<OutboundPaymentResponse>> Get(string identity, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/outbound_payments/{identity}")]
    Task<ApiResponse<OutboundPaymentResponse>> Update(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/outbound_payments/stats")]
    Task<ApiResponse<OutboundPaymentResponse>> Stats([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
