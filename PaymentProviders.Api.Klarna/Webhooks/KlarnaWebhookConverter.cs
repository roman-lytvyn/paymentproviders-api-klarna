using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Klarna.Models;

namespace PaymentProviders.Api.Klarna.Webhooks;

/// <summary>
/// Reads a webhook. The event type decides where the <c>payload</c> goes: the events of
/// <see cref="KlarnaDisputeEvents"/> fill <see cref="KlarnaWebhook.Dispute"/>, the events of
/// <see cref="KlarnaPaymentRequestEvents"/> fill <see cref="KlarnaWebhook.PaymentRequest"/>, every other event fills
/// <see cref="KlarnaWebhook.Other"/>.
/// </summary>
internal sealed class KlarnaWebhookConverter : JsonConverter<KlarnaWebhook>
{
	public override bool CanWrite => false;

	public override KlarnaWebhook? ReadJson(JsonReader reader, Type objectType, KlarnaWebhook? existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
			return null;

		var body = JObject.Load(reader);
		var result = new KlarnaWebhook { Metadata = body["metadata"] is JObject metadata ? metadata.ToObject<KlarnaWebhookMetadata>(serializer) : null };
		if (body["payload"] is not JObject payload)
			return result;

		if (result.Metadata?.EventType?.StartsWith("payment.dispute.", StringComparison.Ordinal) == true)
			result.Dispute = payload.ToObject<PaymentDisputeBody>(serializer);
		else if (result.Metadata?.EventType?.StartsWith("payment.request.", StringComparison.Ordinal) == true)
			result.PaymentRequest = payload.ToObject<PaymentRequestEvent>(serializer);
		else
			result.Other = payload.ToObject<Dictionary<string, dynamic>>(serializer);
		return result;
	}

	public override void WriteJson(JsonWriter writer, KlarnaWebhook? value, JsonSerializer serializer) =>
		throw new NotSupportedException();
}
