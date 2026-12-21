using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The payload of <c>payment.transaction.chargeback</c>.</summary>
public class PaymentTransactionChargebackEvent
{
	[JsonProperty("payment_transaction_id")]
	public string? PaymentTransactionId { get; set; }

	[JsonProperty("payment_transaction_reference")]
	public string? PaymentTransactionReference { get; set; }

	[JsonProperty("payment_dispute_id")]
	public string? PaymentDisputeId { get; set; }

	[JsonProperty("payment_chargeback_id")]
	public string? PaymentChargebackId { get; set; }

	[JsonProperty("chargeback_amount")]
	public long? ChargebackAmount { get; set; }

	[JsonProperty("chargeback_reason")]
	public string? ChargebackReason { get; set; }

	[JsonProperty("chargeback_at")]
	public string? ChargebackAt { get; set; }
}
