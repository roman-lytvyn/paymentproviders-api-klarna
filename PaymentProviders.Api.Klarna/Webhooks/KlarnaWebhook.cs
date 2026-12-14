using Newtonsoft.Json;
using PaymentProviders.Api.Klarna.Models;

namespace PaymentProviders.Api.Klarna.Webhooks;

/// <summary>A webhook: the disputes API, or one registered through the Notifications API.</summary>
[JsonConverter(typeof(KlarnaWebhookConverter))]
public class KlarnaWebhook
{
	/// <summary>What the webhook is about.</summary>
	[JsonProperty("metadata")]
	public KlarnaWebhookMetadata? Metadata { get; set; }

	/// <summary>The dispute of a webhook whose event type is one of <see cref="KlarnaDisputeEvents"/>.</summary>
	[JsonProperty("payload")]
	public PaymentDisputeBody? Dispute { get; set; }

	/// <summary>The payment request of a webhook whose event type is one of <see cref="KlarnaPaymentRequestEvents"/>.</summary>
	public PaymentRequestEvent? PaymentRequest { get; set; }

	/// <summary>The payload of any other webhook.</summary>
	public Dictionary<string, dynamic>? Other { get; set; }
}
