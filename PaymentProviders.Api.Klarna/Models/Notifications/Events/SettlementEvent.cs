using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The payload of <c>settlement.report.*</c> and <c>settlement.payout.*</c>. The payout and file fields are set by the events they belong to.</summary>
public class SettlementEvent
{
	[JsonProperty("settlement_id")]
	public string? SettlementId { get; set; }

	[JsonProperty("settlement_account_id")]
	public string? SettlementAccountId { get; set; }

	[JsonProperty("settlement_account_reference")]
	public string? SettlementAccountReference { get; set; }

	[JsonProperty("settlement_amount")]
	public long? SettlementAmount { get; set; }

	[JsonProperty("currency")]
	public string? Currency { get; set; }

	[JsonProperty("payment_acquiring_account_id")]
	public string? PaymentAcquiringAccountId { get; set; }

	[JsonProperty("payment_acquiring_account_reference")]
	public string? PaymentAcquiringAccountReference { get; set; }

	[JsonProperty("filename")]
	public string? Filename { get; set; }

	[JsonProperty("status_reason")]
	public string? StatusReason { get; set; }

	[JsonProperty("_links")]
	public SettlementLinks? Links { get; set; }

	[JsonProperty("payout_details")]
	public SettlementPayoutDetails? PayoutDetails { get; set; }
}
