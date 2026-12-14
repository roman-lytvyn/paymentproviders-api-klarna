using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Webhooks;

/// <summary>What a webhook is about.</summary>
public class KlarnaWebhookMetadata
{
	/// <summary>One of <see cref="KlarnaDisputeEvents"/> or <see cref="KlarnaPaymentRequestEvents"/>.</summary>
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

	/// <summary>The account the event is about.</summary>
	[JsonProperty("subject_account_id")]
	public string? SubjectAccountId { get; set; }

	/// <summary>The account the webhook belongs to.</summary>
	[JsonProperty("recipient_account_id")]
	public string? RecipientAccountId { get; set; }

	[JsonProperty("product_instance_id")]
	public string? ProductInstanceId { get; set; }

	/// <summary>Whether the event comes from the production system.</summary>
	[JsonProperty("live")]
	public bool? Live { get; set; }
}
