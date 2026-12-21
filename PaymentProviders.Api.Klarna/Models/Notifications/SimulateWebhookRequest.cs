using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class SimulateWebhookRequest
{
	[JsonProperty("event_type")]
	public string EventType { get; set; } = null!;

	[JsonProperty("event_version")]
	public string EventVersion { get; set; } = NotificationWebhookEventVersion.V2;
}
