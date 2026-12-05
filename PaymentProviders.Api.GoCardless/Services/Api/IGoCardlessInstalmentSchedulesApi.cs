using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using Refit;

namespace PaymentProviders.Api.GoCardless.Services.Api;

internal interface IGoCardlessInstalmentSchedulesApi
{
    [Post("/instalment_schedules/create_with_dates")]
    Task<ApiResponse<InstalmentScheduleResponse>> CreateWithDates([Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/instalment_schedules/create_with_schedule")]
    Task<ApiResponse<InstalmentScheduleResponse>> CreateWithSchedule([Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/instalment_schedules")]
    Task<ApiResponse<InstalmentScheduleListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/instalment_schedules/{identity}")]
    Task<ApiResponse<InstalmentScheduleResponse>> Get(string identity, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/instalment_schedules/{identity}")]
    Task<ApiResponse<InstalmentScheduleResponse>> Update(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/instalment_schedules/{identity}/actions/cancel")]
    Task<ApiResponse<InstalmentScheduleResponse>> Cancel(string identity, [Body] IDictionary<string, object> body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
