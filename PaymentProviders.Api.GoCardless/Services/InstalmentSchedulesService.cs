using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class InstalmentSchedulesService
{
    private readonly GoCardlessTransport _transport;

    internal InstalmentSchedulesService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Creates a new instalment schedule object, along with the associated payments. This API is recommended if you know the specific dates you wish to charge. Otherwise, please check out the scheduling version.</summary>
    public Task<GoCardlessResponse<InstalmentScheduleResponse>> CreateWithDatesAsync(InstalmentScheduleCreateWithDatesRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InstalmentSchedulesApi.CreateWithDates(GoCardlessBody.Wrap("instalment_schedules", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates a new instalment schedule object, along with the associated payments. This API is recommended if you wish to use the GoCardless scheduling logic. For finer control over the individual dates, please check out the alternative version.</summary>
    public Task<GoCardlessResponse<InstalmentScheduleResponse>> CreateWithScheduleAsync(InstalmentScheduleCreateWithScheduleRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InstalmentSchedulesApi.CreateWithSchedule(GoCardlessBody.Wrap("instalment_schedules", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Returns a cursor-paginated list of your instalment schedules.</summary>
    public Task<GoCardlessResponse<InstalmentScheduleListResponse>> ListAsync(InstalmentSchedulesListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InstalmentSchedulesApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieves the details of an existing instalment schedule.</summary>
    public Task<GoCardlessResponse<InstalmentScheduleResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InstalmentSchedulesApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Updates an instalment schedule. This accepts only the metadata parameter.</summary>
    public Task<GoCardlessResponse<InstalmentScheduleResponse>> UpdateAsync(string identity, InstalmentScheduleUpdateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InstalmentSchedulesApi.Update(identity, GoCardlessBody.Wrap("instalment_schedules", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Immediately cancels an instalment schedule; no further payments will be collected for it.</summary>
    public Task<GoCardlessResponse<InstalmentScheduleResponse>> CancelAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InstalmentSchedulesApi.Cancel(identity, GoCardlessBody.Wrap("data", null), _transport.Headers(requestOptions), cancellationToken));
}
