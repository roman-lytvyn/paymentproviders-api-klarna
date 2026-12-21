# Klarna API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fklarna?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/klarna/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Fklarna?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/klarna/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Fklarna%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/klarna/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.Klarna)](https://www.nuget.org/packages/PaymentProviders.Api.Klarna)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.Klarna)](https://www.nuget.org/packages/PaymentProviders.Api.Klarna)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/klarna/-/blob/main/LICENSE)

A typed client for the [Klarna APIs](https://docs.klarna.com): payment sessions, authorizations, hosted payment pages,
customer tokens, orders, captures, refunds, disputes, payouts, settlement reports, card settlements and webhook registration (Notifications API).

- **One API key.** Give it your key, the environment and the region.
- **No exceptions for API errors.** Every call returns a response that holds either the result or Klarna's error.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.Klarna
```

## Quick start

1. Sign in to the [Klarna Portal](https://portal.klarna.com/) and switch to the playground for tests.
2. Open Settings > Klarna API credentials and generate a key. The Portal shows the API key (`klarna_test_api_...` or
   `klarna_live_api_...`) and, for some accounts, a username.
3. Create a payment session:

```csharp
using PaymentProviders.Api.Klarna;
using PaymentProviders.Api.Klarna.Models;

var klarna = KlarnaApiClient.Create(apiKey);

var session = await klarna.Sessions.CreateAsync(new SessionCreate
{
    PurchaseCountry = KlarnaCountries.Se,
    PurchaseCurrency = KlarnaCurrencies.Sek,
    Intent = SessionCreateIntent.Buy,
    OrderAmount = 50000,
    OrderLines = new List<OrderLine>
    {
        new OrderLine { Name = "T-shirt", Quantity = 1, UnitPrice = 50000, TotalAmount = 50000 }
    }
});

if (session.IsSuccess)
    Console.WriteLine(session.Value!.ClientToken);
```

Fixed values such as currencies, countries, locales, statuses and states are available as constants, for example `KlarnaCurrencies`, `KlarnaCountries`, `KlarnaLocales`, `SessionIntent` and `MerchantOrderDtoStatus`.

The client token is what your page passes to Klarna to show the payment method.

The client uses the playground unless you ask for production. Klarna also has a host per region:

```csharp
var live = KlarnaApiClient.Create(apiKey, KlarnaEnvironment.Live, KlarnaRegion.NorthAmerica);
```

If your credentials come with a username, set `KlarnaApiSettings.Username` as well.

The Notifications API (`klarna.Notifications`) is global: it uses `api-global.test.klarna.com` in the playground and
`api-global.klarna.com` in production, whatever the region, with the same credentials.

## Common tasks

Amounts are in the smallest unit of the currency: `50000` is 500 Swedish kronor.

### Create an order from an authorization

After the customer authorizes the payment, your page receives an authorization token:

```csharp
var order = await klarna.Authorizations.CreateOrderAsync(authorizationToken, new CreateOrderRequest
{
    PurchaseCountry = KlarnaCountries.Se,
    PurchaseCurrency = KlarnaCurrencies.Sek,
    OrderAmount = 50000,
    OrderLines = new List<OrderLine>
    {
        new OrderLine { Name = "T-shirt", Quantity = 1, UnitPrice = 50000, TotalAmount = 50000 }
    }
});

Console.WriteLine(order.Value!.OrderId);
```

### Capture an order

```csharp
var captured = await klarna.Captures.CreateAsync(orderId, new CaptureObject { CapturedAmount = 50000 });

Console.WriteLine(captured.CaptureId);
```

### Refund an order

```csharp
var refunded = await klarna.Refunds.CreateAsync(orderId, new RefundObject { RefundedAmount = 10000 });

Console.WriteLine(refunded.RefundId);
```

### Send a hosted payment page

```csharp
var page = await klarna.HostedPaymentPages.CreateAsync(new SessionCreationRequestV1
{
    PaymentSessionUrl = $"https://api.playground.klarna.com/payments/v1/sessions/{sessionId}"
});

Console.WriteLine(page.Value!.RedirectUrl);
```

### Answer disputes

```csharp
var disputes = await klarna.Disputes.ListAsync(new DisputesListOptions
{
    State = new[] { PaymentDisputeState.Initiated },
    Size = 50
});

foreach (var dispute in disputes.Value!.Disputes!)
    Console.WriteLine($"{dispute.PaymentDisputeId} {dispute.DisputeReason}");
```

`AcceptLossAsync`, `RespondAsync` and `AppealAsync` answer a dispute, and `UploadAttachmentAsync` adds a file to it:

```csharp
using var content = File.OpenRead("proof.pdf");

var attachment = await klarna.Disputes.UploadAttachmentAsync(paymentDisputeId, new KlarnaFile(content, "proof.pdf"));
```

### Download a settlement report

```csharp
var report = await klarna.Payouts.GetReportCsvAsync(paymentReference);

if (report.IsSuccess)
    File.WriteAllBytes("settlement.csv", report.Value!);
```

## Handling responses

Calls return `KlarnaResponse<T>`, or `KlarnaResponse` when Klarna answers without a body.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when Klarna accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the answer, `null` when the call failed |
| `Error` | what Klarna reported, `null` when the call succeeded |
| `CorrelationId` | quote it when you ask Klarna about a call |
| `CaptureId`, `RefundId` | the id of the capture or refund the call created |
| `Location` | the address of what the call created |

```csharp
var response = await klarna.Orders.GetAsync(orderId);

if (!response.IsSuccess)
    Console.WriteLine($"{response.StatusCode}: {response.Error} ({response.CorrelationId})");
```

## Repeating a call safely

Send an idempotency key with a call that changes something, and repeat the call with the same key. Klarna recommends a
UUID.

```csharp
var key = Guid.NewGuid().ToString();   // store it with your order before the call

var refunded = await klarna.Refunds.CreateAsync(orderId, new RefundObject { RefundedAmount = 10000 },
    new KlarnaRequestOptions { IdempotencyKey = key });
```

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var order = await klarna.Orders.GetAsync(orderId, cancellationToken: timeout.Token);
```

The request timeout is a setting. The third argument of the constructor takes your own `HttpMessageHandler`, for
example for a proxy:

```csharp
var klarna = new KlarnaApiClient(new KlarnaApiSettings
{
    ApiKey = apiKey,
    Environment = KlarnaEnvironment.Live,
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

## Webhooks

### Register a webhook

Webhooks are registered through the API, not the Klarna Partner Portal. Create a signing key (its secret is shown only
once, so store it), then register the address Klarna delivers to:

```csharp
using PaymentProviders.Api.Klarna.Models;
using PaymentProviders.Api.Klarna.Webhooks;

var key = (await klarna.Notifications.CreateSigningKeyAsync()).Value!;   // keep key.Key, Klarna cannot show it again

var webhook = await klarna.Notifications.CreateWebhookAsync(new NotificationWebhookCreate
{
    Url = "https://example.com/klarna/webhook",
    EventTypes = new List<string> { KlarnaPaymentRequestEvents.All },   // or exact event types
    SigningKeyId = key.SigningKeyId!
});
```

`ListWebhooksAsync`, `GetWebhookAsync`, `UpdateWebhookAsync` (for example to disable one) and `DeleteWebhookAsync`
manage webhooks, and `ListSigningKeysAsync`, `GetSigningKeyAsync` and `DeleteSigningKeyAsync` manage keys.
In the playground, `SimulateWebhookAsync(webhookId, eventType)` makes Klarna deliver a sample of any event type the
webhook subscribes to, and returns the sample.

### Receive a webhook

Klarna signs the raw body with HMAC-SHA256 and the secret of the signing key, and sends the hex digest in the
`Klarna-Signature` header (the key in `Klarna-Signing-Key-Id`). Verify the body exactly as received, then read it:

```csharp
app.MapPost("/klarna/webhook", async (HttpRequest request) =>
{
    using var buffer = new MemoryStream();
    await request.Body.CopyToAsync(buffer);
    var body = buffer.ToArray();

    if (!KlarnaWebhookSignature.IsValid(signingKey, body, request.Headers[KlarnaWebhookSignature.SignatureHeader]))
        return Results.Unauthorized();

    var webhook = KlarnaWebhookReader.Parse(Encoding.UTF8.GetString(body));

    if (webhook?.Metadata!.EventType == KlarnaPaymentRequestEvents.Completed)
    {
        // webhook.PaymentRequest holds the payment request: Amount, Currency, PaymentToken, ...
    }

    return Results.Ok();
});
```

`KlarnaWebhookReader.Parse` fills `Dispute` for `payment.dispute.*` events, `PaymentRequest` for
`payment.request.*` events and `Other` (the raw payload) for every other event.

### Callbacks without a signature

The disputes callbacks that Klarna's technical contact turns on carry no signature, only a documented set of sender
addresses. Check the sender, then read the state through the API before you act on it:

```csharp
app.MapPost("/klarna/disputes", async (HttpRequest request) =>
{
    if (!KlarnaCallbackSources.Contains(request.HttpContext.Connection.RemoteIpAddress, KlarnaEnvironment.Playground))
        return Results.Unauthorized();

    var webhook = KlarnaWebhookReader.Parse(await new StreamReader(request.Body).ReadToEndAsync());

    if (webhook?.Metadata!.EventType == KlarnaDisputeEvents.Initiated)
    {
        // webhook.Dispute holds the dispute as the webhook carried it; read the current state
        // with klarna.Disputes.GetAsync(webhook.Dispute.PaymentDisputeId) and handle it
    }

    return Results.Ok();
});
```

Behind a proxy, the address of the connection is the proxy's: take the sender from the header your proxy sets and that
you trust.

[Dispute webhooks](https://docs.klarna.com/acquirer/klarna/after-payments/disputes/disputes-management-v4/api-integration/)
of the disputes API are turned on by your technical contact at Klarna.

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
var klarna = new KlarnaApiClient(new KlarnaApiSettings { ApiKey = apiKey }, new ConsoleApiLogger());
```

> **Careful:** headers and bodies contain your API key and personal data. Do not write them to logs as they are.

## Running the tests

The unit tests need no Klarna account:

```
dotnet test PaymentProviders.Api.Klarna.UnitTests
```

The integration tests call the Klarna playground with the credentials of a playground account. Provide them through
the `KLARNA_API_KEY` (and, when Klarna issued one, `KLARNA_USERNAME`) environment variables, or a JSON file with
`apiKey` and `username` members named by `KLARNA_KEY_FILE`, and run:

```
dotnet test PaymentProviders.Api.Klarna.IntegrationTests
```

Without a key these tests are skipped. The webhook delivery tests also need a public address Klarna can deliver to:
`WEBHOOK_INBOX_URL` and `WEBHOOK_INBOX_TOKEN` name an inbox that accepts requests at `{url}/{channel}` and streams them
to the token's holder. One test registers a temporary webhook for every event type the playground accepts, makes Klarna
send a sample of each with the simulate endpoint, checks the signature of what arrives and reads it, then deletes the
webhook and the key. The tests that cover an already registered webhook also need `KLARNA_WEBHOOK_CHANNEL` (the channel
it delivers to), `KLARNA_WEBHOOK_SIGNING_KEY_ID` and `KLARNA_WEBHOOK_SECRET`, or the `webhookChannel`,
`webhookSigningKeyId` and `webhookSecret` members of the key file.

A run also writes `endpoints.txt` next to the test assembly: every endpoint of the client, marked as successful, as
refused or not callable with the reason listed in `SandboxLimits.cs`, or as pending. The pipeline fails on an endpoint
with neither a successful call nor a reason.

## License

[MIT](https://git.lytvyn.org/payments/api/klarna/-/blob/main/LICENSE)
