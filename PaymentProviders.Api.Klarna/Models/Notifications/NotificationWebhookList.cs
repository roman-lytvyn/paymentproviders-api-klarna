using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class NotificationWebhookList
{
	[JsonProperty("webhooks")]
	public List<NotificationWebhook>? Webhooks { get; set; }
}
