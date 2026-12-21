using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Klarna.Models;

namespace PaymentProviders.Api.Klarna.Webhooks;

/// <summary>Reads a webhook. The event type decides which payload property of <see cref="KlarnaWebhook"/> the <c>payload</c> fills.</summary>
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

		var type = result.Metadata?.EventType ?? string.Empty;
		if (Is(type, "payment.dispute."))
			result.Dispute = payload.ToObject<PaymentDisputeBody>(serializer);
		else if (Is(type, "payment.request."))
			result.PaymentRequest = payload.ToObject<PaymentRequestEvent>(serializer);
		else if (Is(type, "partner.account.state-change."))
			result.PartnerAccountState = payload.ToObject<PartnerAccountStateEvent>(serializer);
		else if (Is(type, "partner.account.change."))
			result.PartnerAccountChange = payload.ToObject<PartnerAccountChangeEvent>(serializer);
		else if (Is(type, "identity.customer-token."))
			result.CustomerTokenRevoked = payload.ToObject<CustomerTokenRevokedEvent>(serializer);
		else if (Is(type, "identity.request."))
			result.IdentityRequest = payload.ToObject<IdentityRequestEvent>(serializer);
		else if (Is(type, "payment.transaction.state-change."))
			result.PaymentTransactionState = payload.ToObject<PaymentTransactionStateEvent>(serializer);
		else if (type == "payment.transaction.captured")
			result.PaymentTransactionCaptured = payload.ToObject<PaymentTransactionCapturedEvent>(serializer);
		else if (type == "payment.transaction.chargeback")
			result.PaymentTransactionChargeback = payload.ToObject<PaymentTransactionChargebackEvent>(serializer);
		else if (type == "payment.transaction.refunded")
			result.PaymentTransactionRefunded = payload.ToObject<PaymentTransactionRefundedEvent>(serializer);
		else if (Is(type, "payment.funding."))
			result.PaymentFunding = payload.ToObject<PaymentFundingEvent>(serializer);
		else if (Is(type, "settlement."))
			result.Settlement = payload.ToObject<SettlementEvent>(serializer);
		else if (Is(type, "partner.compliance.decision."))
			result.ComplianceDecision = payload.ToObject<ComplianceDecisionEvent>(serializer);
		else if (Is(type, "partner.risk.payment-account.customer-protection."))
			result.CustomerProtection = payload.ToObject<CustomerProtectionEvent>(serializer);
		return result;
	}

	private static bool Is(string type, string prefix) => type.StartsWith(prefix, StringComparison.Ordinal);

	public override void WriteJson(JsonWriter writer, KlarnaWebhook? value, JsonSerializer serializer) =>
		throw new NotSupportedException();
}
