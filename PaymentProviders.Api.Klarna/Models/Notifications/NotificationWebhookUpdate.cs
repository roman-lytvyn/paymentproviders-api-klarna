using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The parts of a webhook to change; what is left empty stays as it is.</summary>
public class NotificationWebhookUpdate
{
	[JsonProperty("url")]
	public string? Url { get; set; }

	[JsonProperty("event_types")]
	public List<string>? EventTypes { get; set; }

	[JsonProperty("event_version")]
	public string? EventVersion { get; set; }

	[JsonProperty("signing_key_id")]
	public string? SigningKeyId { get; set; }

	/// <summary>One of <see cref="NotificationWebhookStatus"/>.</summary>
	[JsonProperty("status")]
	public string? Status { get; set; }
}
