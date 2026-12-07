using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Klarna.Transport;

namespace PaymentProviders.Api.Klarna.Webhooks;

/// <summary>A webhook of the disputes API.</summary>
public class KlarnaWebhook
{
	[JsonProperty("metadata")]
	public KlarnaWebhookMetadata? Metadata { get; set; }

	/// <summary>Everything the webhook carries besides <see cref="Metadata"/>.</summary>
	[JsonExtensionData]
	public IDictionary<string, dynamic> Data { get; set; } = new Dictionary<string, dynamic>();

	/// <summary>Reads the body of a webhook. Returns <c>null</c> when it is not a webhook with metadata.</summary>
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
