using Newtonsoft.Json;
using PaymentProviders.Api.Klarna.Models;

namespace PaymentProviders.Api.Klarna.Webhooks;

/// <summary>
/// A webhook: the disputes API, or one registered through the Notifications API. Exactly one of the payload properties
/// is set, the one that matches the event type; an event type this library does not know leaves all of them empty.
/// </summary>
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

	/// <summary><c>partner.account.state-change.*</c>.</summary>
	public PartnerAccountStateEvent? PartnerAccountState { get; set; }

	/// <summary><c>partner.account.change.*</c>.</summary>
	public PartnerAccountChangeEvent? PartnerAccountChange { get; set; }

	/// <summary><c>identity.customer-token.state-change.revoked</c>.</summary>
	public CustomerTokenRevokedEvent? CustomerTokenRevoked { get; set; }

	/// <summary><c>identity.request.state-change.*</c>.</summary>
	public IdentityRequestEvent? IdentityRequest { get; set; }

	/// <summary><c>payment.transaction.state-change.*</c>.</summary>
	public PaymentTransactionStateEvent? PaymentTransactionState { get; set; }

	/// <summary><c>payment.transaction.captured</c>.</summary>
	public PaymentTransactionCapturedEvent? PaymentTransactionCaptured { get; set; }

	/// <summary><c>payment.transaction.chargeback</c>.</summary>
	public PaymentTransactionChargebackEvent? PaymentTransactionChargeback { get; set; }

	/// <summary><c>payment.transaction.refunded</c>.</summary>
	public PaymentTransactionRefundedEvent? PaymentTransactionRefunded { get; set; }

	/// <summary><c>payment.funding.state-change.*</c>.</summary>
	public PaymentFundingEvent? PaymentFunding { get; set; }

	/// <summary><c>settlement.report.*</c> and <c>settlement.payout.*</c>.</summary>
	public SettlementEvent? Settlement { get; set; }

	/// <summary><c>partner.compliance.decision.*</c>.</summary>
	public ComplianceDecisionEvent? ComplianceDecision { get; set; }

	/// <summary><c>partner.risk.payment-account.customer-protection.state-change</c>.</summary>
	public CustomerProtectionEvent? CustomerProtection { get; set; }
}
