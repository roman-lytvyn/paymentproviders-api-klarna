using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Webhooks;

/// <summary>What a webhook is about.</summary>
public class KlarnaWebhookMetadata
{
	/// <summary>One of <see cref="KlarnaDisputeEvents"/>.</summary>
	[JsonProperty("event_type")]
	public string? EventType { get; set; }

	[JsonProperty("event_id")]
	public string? EventId { get; set; }

	[JsonProperty("event_version")]
	public string? EventVersion { get; set; }

	[JsonProperty("occurred_at")]
	public string? OccurredAt { get; set; }

	[JsonProperty("webhook_id")]
	public string? WebhookId { get; set; }

	[JsonProperty("merchant_id")]
	public string? MerchantId { get; set; }

	/// <summary>Whether the event comes from the production system.</summary>
	[JsonProperty("live")]
	public bool? Live { get; set; }
}
