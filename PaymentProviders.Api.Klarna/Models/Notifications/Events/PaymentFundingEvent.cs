using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The payload of <c>payment.funding.state-change.*</c>.</summary>
public class PaymentFundingEvent
{
	[JsonProperty("payment_transaction_id")]
	public string? PaymentTransactionId { get; set; }

	[JsonProperty("payment_transaction_reference")]
	public string? PaymentTransactionReference { get; set; }

	[JsonProperty("payment_funding")]
	public PaymentFundingState? PaymentFunding { get; set; }
}
