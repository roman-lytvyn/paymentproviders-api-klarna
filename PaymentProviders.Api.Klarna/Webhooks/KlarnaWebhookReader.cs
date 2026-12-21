using Newtonsoft.Json;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna.Webhooks;

/// <summary>Reads the body of a webhook.</summary>
public static class KlarnaWebhookReader
{
	/// <summary>Reads the body of a webhook. Returns <c>null</c> when it is not a webhook with an event type.</summary>
	public static KlarnaWebhook? Parse(string? body)
	{
		if (string.IsNullOrWhiteSpace(body))
			return null;

		try
		{
			var webhook = JsonConvert.DeserializeObject<KlarnaWebhook>(body!, KlarnaTransport.JsonSettings);
			return webhook?.Metadata?.EventType == null ? null : webhook;
		}
		catch (JsonException)
		{
			return null;
		}
	}
}
