using PaymentProviders.Api.Klarna.Models;
using PaymentProviders.Api.Klarna.Transport;
using PaymentProviders.Api.Klarna.Webhooks;

namespace PaymentProviders.Api.Klarna.Services;

/// <summary>
/// The Notifications API: signing keys and webhooks. It lives on a global host that does not depend on the region,
/// <c>api-global.test.klarna.com</c> for the playground and <c>api-global.klarna.com</c> for production, and accepts the
/// same credentials as the other APIs.
/// </summary>
public sealed class NotificationsService
{
	private readonly KlarnaTransport _transport;

	internal NotificationsService(KlarnaTransport transport) => _transport = transport;

	/// <summary>List signing keys.</summary>
	public Task<KlarnaResponse<SigningKeyList>> ListSigningKeysAsync(KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.NotificationsApi.ListSigningKeys(_transport.Headers(requestOptions), cancellationToken));

	/// <summary>Create a signing key. The response holds the secret, which Klarna shows only once.</summary>
	public Task<KlarnaResponse<SigningKey>> CreateSigningKeyAsync(KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.NotificationsApi.CreateSigningKey(_transport.Headers(requestOptions), cancellationToken));

	/// <summary>Get a signing key, without its secret.</summary>
	public Task<KlarnaResponse<SigningKeyInfo>> GetSigningKeyAsync(string signingKeyId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.NotificationsApi.GetSigningKey(signingKeyId, _transport.Headers(requestOptions), cancellationToken));

	/// <summary>Delete a signing key.</summary>
	public Task<KlarnaResponse> DeleteSigningKeyAsync(string signingKeyId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.SendEmptyAsync(_transport.NotificationsApi.DeleteSigningKey(signingKeyId, _transport.Headers(requestOptions), cancellationToken));

	/// <summary>List webhooks.</summary>
	public Task<KlarnaResponse<NotificationWebhookList>> ListWebhooksAsync(KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.NotificationsApi.ListWebhooks(_transport.Headers(requestOptions), cancellationToken));

	/// <summary>Register a webhook.</summary>
	public Task<KlarnaResponse<NotificationWebhook>> CreateWebhookAsync(NotificationWebhookCreate body, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.NotificationsApi.CreateWebhook(body, _transport.Headers(requestOptions), cancellationToken));

	/// <summary>Get a webhook.</summary>
	public Task<KlarnaResponse<NotificationWebhook>> GetWebhookAsync(string webhookId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.NotificationsApi.GetWebhook(webhookId, _transport.Headers(requestOptions), cancellationToken));

	/// <summary>Change a webhook.</summary>
	public Task<KlarnaResponse<NotificationWebhook>> UpdateWebhookAsync(string webhookId, NotificationWebhookUpdate body, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.NotificationsApi.UpdateWebhook(webhookId, body, _transport.Headers(requestOptions), cancellationToken));

	/// <summary>Delete a webhook.</summary>
	public Task<KlarnaResponse> DeleteWebhookAsync(string webhookId, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.SendEmptyAsync(_transport.NotificationsApi.DeleteWebhook(webhookId, _transport.Headers(requestOptions), cancellationToken));

	/// <summary>
	/// Makes Klarna deliver a sample event to a webhook (test environment only). The webhook must subscribe to the event
	/// type. The sample is also returned.
	/// </summary>
	/// <param name="webhookId">The webhook to deliver to.</param>
	/// <param name="eventType">One of <see cref="KlarnaPaymentRequestEvents"/>, or another event type the webhook subscribes to.</param>
	/// <param name="eventVersion">The webhook format, <see cref="NotificationWebhookEventVersion.V2"/> by default.</param>
	public Task<KlarnaResponse<KlarnaWebhook>> SimulateWebhookAsync(string webhookId, string eventType, string eventVersion = NotificationWebhookEventVersion.V2, KlarnaRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.SendAsync(_transport.NotificationsApi.SimulateWebhook(webhookId, new SimulateWebhookRequest { EventType = eventType, EventVersion = eventVersion }, _transport.Headers(requestOptions), cancellationToken));
}
