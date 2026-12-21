using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The payload of <c>payment.transaction.captured</c>.</summary>
public class PaymentTransactionCapturedEvent
{
	[JsonProperty("payment_transaction_id")]
	public string? PaymentTransactionId { get; set; }

	[JsonProperty("payment_transaction_reference")]
	public string? PaymentTransactionReference { get; set; }

	[JsonProperty("payment_capture_id")]
	public string? PaymentCaptureId { get; set; }

	[JsonProperty("capture_amount")]
	public long? CaptureAmount { get; set; }

	[JsonProperty("payment_capture_reference")]
	public string? PaymentCaptureReference { get; set; }

	[JsonProperty("captured_at")]
	public string? CapturedAt { get; set; }
}
