using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The payload of a <c>payment.request.*</c> webhook: the payment request as it stands after the event.</summary>
public class PaymentRequestEvent
{
	[JsonProperty("payment_request_id")]
	public string? PaymentRequestId { get; set; }

	[JsonProperty("payment_request_reference")]
	public string? PaymentRequestReference { get; set; }

	/// <summary>For example <c>SUBMITTED</c>, <c>IN_PROGRESS</c>, <c>COMPLETED</c>, <c>CANCELED</c>, <c>EXPIRED</c> or <c>DECLINED</c>.</summary>
	[JsonProperty("state")]
	public string? State { get; set; }

	[JsonProperty("state_reason")]
	public string? StateReason { get; set; }

	/// <summary>In minor units, set when the payment request completed.</summary>
	[JsonProperty("amount")]
	public long? Amount { get; set; }

	[JsonProperty("currency")]
	public string? Currency { get; set; }

	[JsonProperty("created_at")]
	public string? CreatedAt { get; set; }

	[JsonProperty("updated_at")]
	public string? UpdatedAt { get; set; }

	[JsonProperty("expires_at")]
	public string? ExpiresAt { get; set; }

	[JsonProperty("payment_token")]
	public string? PaymentToken { get; set; }

	[JsonProperty("klarna_network_session_token")]
	public string? KlarnaNetworkSessionToken { get; set; }

	/// <summary>Set by <c>payment.request.updated</c>: the new values of the fields that changed.</summary>
	[JsonProperty("updated_fields")]
	public Dictionary<string, dynamic>? UpdatedFields { get; set; }

	/// <summary>Set by <c>payment.request.updated</c>: the values the changed fields had before.</summary>
	[JsonProperty("previous_fields")]
	public Dictionary<string, dynamic>? PreviousFields { get; set; }
}
