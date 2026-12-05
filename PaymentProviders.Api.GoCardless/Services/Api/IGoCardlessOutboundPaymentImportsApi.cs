using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using Refit;

namespace PaymentProviders.Api.GoCardless.Services.Api;

internal interface IGoCardlessOutboundPaymentImportsApi
{
    [Get("/outbound_payment_imports")]
    Task<ApiResponse<OutboundPaymentImportListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/outbound_payment_imports")]
    Task<ApiResponse<OutboundPaymentImportResponse>> Create([Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/outbound_payment_imports/{identity}")]
    Task<ApiResponse<OutboundPaymentImportResponse>> Get(string identity, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
