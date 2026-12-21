using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The payload of <c>payment.transaction.state-change.*</c>.</summary>
public class PaymentTransactionStateEvent
{
	[JsonProperty("payment_transaction_id")]
	public string? PaymentTransactionId { get; set; }

	[JsonProperty("payment_transaction_reference")]
	public string? PaymentTransactionReference { get; set; }

	[JsonProperty("state")]
	public string? State { get; set; }

	[JsonProperty("state_reason")]
	public string? StateReason { get; set; }

	[JsonProperty("previous_state")]
	public string? PreviousState { get; set; }

	[JsonProperty("currency")]
	public string? Currency { get; set; }

	[JsonProperty("payment_amount")]
	public long? PaymentAmount { get; set; }

	[JsonProperty("amount")]
	public long? Amount { get; set; }

	[JsonProperty("remaining_authorization_amount")]
	public long? RemainingAuthorizationAmount { get; set; }

	[JsonProperty("created_at")]
	public string? CreatedAt { get; set; }

	[JsonProperty("expires_at")]
	public string? ExpiresAt { get; set; }

	[JsonProperty("payment_account")]
	public PaymentTransactionAccount? PaymentAccount { get; set; }

	[JsonProperty("payment_acquiring_account")]
	public PaymentTransactionAcquiringAccount? PaymentAcquiringAccount { get; set; }
}
