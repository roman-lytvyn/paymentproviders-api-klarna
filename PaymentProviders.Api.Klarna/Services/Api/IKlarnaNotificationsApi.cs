using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Klarna.Models;
using PaymentProviders.Api.Klarna.Webhooks;
using Refit;

namespace PaymentProviders.Api.Klarna.Services.Api;

internal interface IKlarnaNotificationsApi
{
    [Get("/v2/notification/signing-keys")]
    Task<ApiResponse<SigningKeyList>> ListSigningKeys([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/notification/signing-keys")]
    Task<ApiResponse<SigningKey>> CreateSigningKey([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/notification/signing-keys/{signingKeyId}")]
    Task<ApiResponse<SigningKeyInfo>> GetSigningKey(string signingKeyId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/notification/signing-keys/{signingKeyId}")]
    Task<ApiResponse<string>> DeleteSigningKey(string signingKeyId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/notification/webhooks")]
    Task<ApiResponse<NotificationWebhookList>> ListWebhooks([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/notification/webhooks")]
    Task<ApiResponse<NotificationWebhook>> CreateWebhook([Body] NotificationWebhookCreate body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/notification/webhooks/{webhookId}")]
    Task<ApiResponse<NotificationWebhook>> GetWebhook(string webhookId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/v2/notification/webhooks/{webhookId}")]
    Task<ApiResponse<NotificationWebhook>> UpdateWebhook(string webhookId, [Body] NotificationWebhookUpdate body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/notification/webhooks/{webhookId}")]
    Task<ApiResponse<string>> DeleteWebhook(string webhookId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/notification/webhooks/{webhookId}/simulate")]
    Task<ApiResponse<KlarnaWebhook>> SimulateWebhook(string webhookId, [Body] SimulateWebhookRequest body, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
