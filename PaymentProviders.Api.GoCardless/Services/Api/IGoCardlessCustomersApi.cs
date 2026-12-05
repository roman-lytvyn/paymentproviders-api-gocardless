using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using Refit;

namespace PaymentProviders.Api.GoCardless.Services.Api;

internal interface IGoCardlessCustomersApi
{
    [Get("/customers")]
    Task<ApiResponse<CustomerListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/customers")]
    Task<ApiResponse<CustomerResponse>> Create([Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/customers/{identity}")]
    Task<ApiResponse<CustomerResponse>> Get(string identity, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/customers/{identity}")]
    Task<ApiResponse<CustomerResponse>> Update(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/customers/{identity}")]
    Task<ApiResponse<CustomerResponse>> Remove(string identity, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/customers/{identity}/date_of_birth")]
    Task<ApiResponse<CustomerResponse>> SubmitDateOfBirth(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
