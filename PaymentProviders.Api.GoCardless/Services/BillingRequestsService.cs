using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Transport;

namespace PaymentProviders.Api.GoCardless.Services;

public sealed partial class BillingRequestsService
{
    private readonly GoCardlessTransport _transport;

    internal BillingRequestsService(GoCardlessTransport transport) => _transport = transport;

    /// <summary>Returns a cursor-paginated list of your billing requests.</summary>
    public Task<GoCardlessResponse<BillingRequestListResponse>> ListAsync(BillingRequestsListOptions? options = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestsApi.List(GoCardlessQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Important: All properties associated with <c>subscription_request</c> and <c>instalment_schedule_request</c> are only supported for ACH and PAD schemes.</summary>
    public Task<GoCardlessResponse<BillingRequestResponse>> CreateAsync(BillingRequestCreateRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestsApi.Create(GoCardlessBody.Wrap("billing_requests", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>If the billing request has a pending <c>collect_customer_details</c> action, this endpoint can be used to collect the details in order to complete it.</summary>
    public Task<GoCardlessResponse<BillingRequestResponse>> CollectCustomerDetailsAsync(string identity, BillingRequestCollectCustomerDetailsRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestsApi.CollectCustomerDetails(identity, GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>If the billing request has a pending <c>collect_bank_account</c> action, this endpoint can be used to collect the details in order to complete it.</summary>
    public Task<GoCardlessResponse<BillingRequestResponse>> CollectBankAccountAsync(string identity, BillingRequestCollectBankAccountRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestsApi.CollectBankAccount(identity, GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>This is needed when you have a mandate request. As a scheme compliance rule we are required to allow the payer to crosscheck the details entered by them and confirm it.</summary>
    public Task<GoCardlessResponse<BillingRequestResponse>> ConfirmPayerDetailsAsync(string identity, BillingRequestConfirmPayerDetailsRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestsApi.ConfirmPayerDetails(identity, GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>If a billing request is ready to be fulfilled, call this endpoint to cause it to fulfil, executing the payment.</summary>
    public Task<GoCardlessResponse<BillingRequestResponse>> FulfilAsync(string identity, BillingRequestFulfilRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestsApi.Fulfil(identity, GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Immediately cancels a billing request, causing all billing request flows to expire.</summary>
    public Task<GoCardlessResponse<BillingRequestResponse>> CancelAsync(string identity, BillingRequestCancelRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestsApi.Cancel(identity, GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetches a billing request</summary>
    public Task<GoCardlessResponse<BillingRequestResponse>> GetAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestsApi.Get(identity, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Notifies the customer linked to the billing request, asking them to authorise it. Currently, the customer can only be notified by email.</summary>
    public Task<GoCardlessResponse<BillingRequestResponse>> NotifyAsync(string identity, BillingRequestNotifyRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestsApi.Notify(identity, GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Triggers a fallback from the open-banking flow to direct debit. Note, the billing request must have fallback enabled.</summary>
    public Task<GoCardlessResponse<BillingRequestResponse>> FallbackAsync(string identity, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestsApi.Fallback(identity, GoCardlessBody.Wrap("data", null), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>This will allow for the updating of the currency and subsequently the scheme if needed for a Billing Request. This will only be available for mandate only flows which do not have the lock_currency flag set to true on the Billing Request Flow. It will also not support any request which has a payments request.</summary>
    public Task<GoCardlessResponse<BillingRequestResponse>> ChooseCurrencyAsync(string identity, BillingRequestChooseCurrencyRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestsApi.ChooseCurrency(identity, GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates an Institution object and attaches it to the Billing Request</summary>
    public Task<GoCardlessResponse<BillingRequestResponse>> SelectInstitutionAsync(string identity, BillingRequestSelectInstitutionRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestsApi.SelectInstitution(identity, GoCardlessBody.Wrap("data", request), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates a billing request and completes any specified actions in a single request. This endpoint allows you to create a billing request and immediately complete actions such as collecting customer details, bank account details, or other required actions.</summary>
    public Task<GoCardlessResponse<BillingRequestWithActionResponse>> CreateWithActionsAsync(BillingRequestWithActionCreateWithActionsRequest? request = null, GoCardlessRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingRequestsApi.CreateWithActions(GoCardlessBody.Wrap("billing_request_with_actions", request), _transport.Headers(requestOptions), cancellationToken));
}
