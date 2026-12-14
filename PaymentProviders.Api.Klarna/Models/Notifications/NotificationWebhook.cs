using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>A webhook registered with the Notifications API.</summary>
public class NotificationWebhook
{
	[JsonProperty("webhook_id")]
	public string? WebhookId { get; set; }

	[JsonProperty("url")]
	public string? Url { get; set; }

	/// <summary>Event types or patterns such as <c>payment.request.*</c>.</summary>
	[JsonProperty("event_types")]
	public List<string>? EventTypes { get; set; }

	[JsonProperty("event_version")]
	public string? EventVersion { get; set; }

	[JsonProperty("signing_key_id")]
	public string? SigningKeyId { get; set; }

	/// <summary>One of <see cref="NotificationWebhookStatus"/>.</summary>
	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("created_at")]
	public string? CreatedAt { get; set; }

	[JsonProperty("updated_at")]
	public string? UpdatedAt { get; set; }
}
