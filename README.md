# GoCardless API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fgocardless?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/gocardless/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Fgocardless?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/gocardless/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Fgocardless%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/gocardless/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.GoCardless)](https://www.nuget.org/packages/PaymentProviders.Api.GoCardless)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.GoCardless)](https://www.nuget.org/packages/PaymentProviders.Api.GoCardless)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/gocardless/-/blob/main/LICENSE)

A typed client for the [GoCardless API](https://developer.gocardless.com/api-reference): billing requests, customers,
mandates, payments, subscriptions, instalments, refunds, payouts, outbound payments, events and webhooks.

- **One access token.** Give it your access token, choose sandbox or live, and call the API.
- **No exceptions for API errors.** Every call returns a response that holds either the result or GoCardless's error.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.GoCardless
```

## Quick start

1. Sign in to the [GoCardless sandbox dashboard](https://manage-sandbox.gocardless.com/) (the live dashboard is
   https://manage.gocardless.com/).
2. Open Developers > Create > Access token, choose read-write access and copy the token. It is shown only once. See
   [Making your first request](https://developer.gocardless.com/getting-started/api/making-your-first-request).
3. List your customers:

```csharp
using PaymentProviders.Api.GoCardless;

var gocardless = GoCardlessApiClient.Create(accessToken);

var customers = await gocardless.Customers.ListAsync();

if (customers.IsSuccess)
    Console.WriteLine($"{customers.Value!.Customers!.Count} customers");
```

`Create` talks to the sandbox. For real money pass the environment, with a token created there:

```csharp
var gocardless = GoCardlessApiClient.Create(accessToken, GoCardlessEnvironment.Live);
```

## Common tasks

Amounts are in the smallest unit of the currency, such as pence or cents.

### Ask a customer to set up a Direct Debit

A billing request describes what you want from the customer; a flow gives you the page where they authorise it.

```csharp
var request = await gocardless.BillingRequests.CreateAsync(new BillingRequestCreateRequest
{
    MandateRequest = new BillingRequestCreateRequestMandateRequest { Currency = "GBP" }
});

var flow = await gocardless.BillingRequestFlows.CreateAsync(new BillingRequestFlowCreateRequest
{
    RedirectUri = "https://example.com/thanks",
    Links = new BillingRequestFlowCreateRequestLinks { BillingRequest = request.Value!.BillingRequests!.Id }
});

Console.WriteLine($"Send the customer to {flow.Value!.BillingRequestFlows!.AuthorisationUrl}");
```

### Collect a payment

```csharp
var payment = await gocardless.Payments.CreateAsync(new PaymentCreateRequest
{
    Amount = 1000,
    Currency = PaymentCreateRequestCurrency.Gbp,
    Links = new PaymentCreateRequestLinks { Mandate = mandateId }
}, new GoCardlessRequestOptions { IdempotencyKey = orderId });
```

### Collect the same amount every month

```csharp
var subscription = await gocardless.Subscriptions.CreateAsync(new SubscriptionCreateRequest
{
    Amount = 1500,
    Currency = "GBP",
    IntervalUnit = SubscriptionCreateRequestIntervalUnit.Monthly,
    Links = new SubscriptionCreateRequestLinks { Mandate = mandateId }
});
```

### Refund a payment

```csharp
var refund = await gocardless.Refunds.CreateAsync(new RefundCreateRequest
{
    Amount = 500,
    TotalAmountConfirmation = 500,   // everything refunded of this payment, this refund included
    Links = new RefundCreateRequestLinks { Payment = paymentId }
});
```

### Cancel a payment

```csharp
var cancelled = await gocardless.Payments.CancelAsync(paymentId);
```

### Go through a list page by page

```csharp
var options = new PaymentsListOptions { Limit = 100 };
do
{
    var page = await gocardless.Payments.ListAsync(options);
    if (!page.IsSuccess)
        break;

    foreach (var payment in page.Value!.Payments!)
        Console.WriteLine($"{payment.Id} {payment.Status}");

    options.After = page.Value.Meta?.Cursors?.After;
} while (options.After != null);
```

## Handling responses

Calls return `GoCardlessResponse<T>`.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when GoCardless accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the answer, `null` when the call failed |
| `Error` | what GoCardless reported, `null` when the call succeeded |

`Value` has the shape of GoCardless's answers: the resource sits under its name, such as `Value.Payments`, and a list
adds `Value.Meta` with the cursors.

`IsSuccess` says that GoCardless accepted the request, not that money moved: a payment is collected after the call returns, so
follow its `Status` or the webhooks.

```csharp
var response = await gocardless.Payments.GetAsync(paymentId);

if (!response.IsSuccess)
{
    Console.WriteLine($"{response.StatusCode}: {response.Error!.Type} {response.Error.Message} {response.Error.RequestId}");

    foreach (var detail in response.Error.Errors)
        Console.WriteLine($"{detail.Field} {detail.Reason} {detail.Message}");
}
```

## Repeating a call safely

Give a create call an idempotency key, such as your order number. Sending it again does not create a second resource:
GoCardless answers with an error that names the first one.

```csharp
var response = await gocardless.Payments.CreateAsync(new PaymentCreateRequest
{
    Amount = 1000,
    Currency = PaymentCreateRequestCurrency.Gbp,
    Links = new PaymentCreateRequestLinks { Mandate = mandateId }
}, new GoCardlessRequestOptions { IdempotencyKey = orderId });

if (response.Error?.ConflictingResourceId is { } existingId)
{
    var existing = await gocardless.Payments.GetAsync(existingId);
}
```

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var payment = await gocardless.Payments.GetAsync(paymentId, cancellationToken: timeout.Token);
```

The request timeout is a setting. The third argument of the constructor takes your own `HttpMessageHandler`, for
example for a proxy:

```csharp
var gocardless = new GoCardlessApiClient(new GoCardlessApiSettings
{
    AccessToken = accessToken,
    Environment = GoCardlessEnvironment.Live,
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

The library does not sign requests. If your account requires signed requests, add the signature in your own
`HttpMessageHandler`.

## Webhooks

Create a webhook endpoint in the GoCardless Dashboard. The `Action` of an event is one of `GoCardlessEventActions`. Check the signature on the **raw** request body before
trusting a webhook. One webhook carries several events:

```csharp
using PaymentProviders.Api.GoCardless.Models;
using PaymentProviders.Api.GoCardless.Webhooks;

var verifier = new GoCardlessWebhookVerifier(webhookSecret);

app.MapPost("/gocardless/events", async (HttpRequest request) =>
{
    var body = await new StreamReader(request.Body).ReadToEndAsync();

    if (!verifier.Verify(request.Headers["Webhook-Signature"], body))
        return Results.StatusCode(498);

    foreach (var notification in GoCardlessWebhookVerifier.Parse(body).Events)
    {
        if (notification.ResourceType == GoCardlessEventResourceType.Payments && notification.Action == GoCardlessEventActions.Confirmed)
        {
            var paymentId = notification.Links!.Payment;
            // handle the payment
        }
    }

    return Results.NoContent();
});
```

`notification.Details` is typed: `Cause`, `Origin` (`EventDetailsOrigin`), `Scheme` (`EventDetailsScheme`), `ReasonCode`, `WillAttemptRetry` and
`NotRetriedReason` say why a payment failed or whether GoCardless retries it. `notification.Links` names the resource the event is about.

## Logging

Implement [`IApiLogger`](https://git.lytvyn.org/payments/api/core/-/blob/main/PaymentProviders.Api.Core/IApiLogger.cs)
to see every request and response:

```csharp
using PaymentProviders.Api.Core;

public class ConsoleApiLogger : IApiLogger
{
    public Task LogAsync(ApiLogItem item)
    {
        Console.WriteLine($"{item.Request?.Method} {item.Request?.Uri} -> {(int?)item.Response?.StatusCode} in {item.Duration.TotalMilliseconds:F0} ms");
        return Task.CompletedTask;
    }
}
```

```csharp
var gocardless = new GoCardlessApiClient(new GoCardlessApiSettings { AccessToken = accessToken }, new ConsoleApiLogger());
```

> **Careful:** headers and bodies contain your access token and personal data. Do not write them to logs as they are.

## Running the tests

The unit tests need no GoCardless account:

```
dotnet test PaymentProviders.Api.GoCardless.UnitTests
```

The integration tests call the GoCardless sandbox with an access token of a sandbox account. Provide it through the
`GOCARDLESS_ACCESS_TOKEN` environment variable (or a JSON file with an `accessToken` member, named by
`GOCARDLESS_KEY_FILE`) and run:

```
dotnet test PaymentProviders.Api.GoCardless.IntegrationTests
```

Without a token these tests are skipped. GoCardless has no API to register a webhook endpoint, so the webhook tests need
a webhook endpoint of the sandbox account that points to a channel of the webhook inbox: set `WEBHOOK_INBOX_URL`,
`WEBHOOK_INBOX_TOKEN`, `GOCARDLESS_WEBHOOK_CHANNEL` and `GOCARDLESS_WEBHOOK_SECRET`. Each test waits for the real
delivery and checks its signature. Real deliveries are received for the events of mandates (`created`, `active`, `submitted`, `failed`,
`expired`, `transferred`) and of payments (`created`, `confirmed`, `failed`, `paid_out`, `charged_back`, `chargeback_settled`,
`late_failure_settled`), caused by scenarios of the sandbox simulator.

A run also writes `endpoints.txt` next to the test assembly: every endpoint of the client, marked as successful, as
refused by GoCardless with the reason listed in `SandboxLimits.cs`, or as pending. The pipeline fails on an endpoint with
neither a successful call nor a reason.

## License

[MIT](https://git.lytvyn.org/payments/api/gocardless/-/blob/main/LICENSE)
