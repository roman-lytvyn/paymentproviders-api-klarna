using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The payload of <c>payment.transaction.refunded</c>.</summary>
public class PaymentTransactionRefundedEvent
{
	[JsonProperty("payment_transaction_id")]
	public string? PaymentTransactionId { get; set; }

	[JsonProperty("payment_transaction_reference")]
	public string? PaymentTransactionReference { get; set; }

	[JsonProperty("payment_refund_id")]
	public string? PaymentRefundId { get; set; }

	[JsonProperty("payment_capture_id")]
	public string? PaymentCaptureId { get; set; }

	[JsonProperty("refund_amount")]
	public long? RefundAmount { get; set; }

	[JsonProperty("payment_refund_reference")]
	public string? PaymentRefundReference { get; set; }

	[JsonProperty("refunded_at")]
	public string? RefundedAt { get; set; }
}
