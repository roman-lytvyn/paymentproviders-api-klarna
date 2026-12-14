using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>A webhook to register.</summary>
public class NotificationWebhookCreate
{
	/// <summary>The address Klarna delivers to.</summary>
	[JsonProperty("url")]
	public string Url { get; set; } = null!;

	/// <summary>Event types or patterns such as <c>payment.request.*</c>.</summary>
	[JsonProperty("event_types")]
	public List<string> EventTypes { get; set; } = new();

	[JsonProperty("event_version")]
	public string EventVersion { get; set; } = NotificationWebhookEventVersion.V2;

	/// <summary>The signing key whose secret signs the deliveries.</summary>
	[JsonProperty("signing_key_id")]
	public string SigningKeyId { get; set; } = null!;

	/// <summary>One of <see cref="NotificationWebhookStatus"/>; Klarna enables the webhook when omitted.</summary>
	[JsonProperty("status")]
	public string? Status { get; set; }
}
