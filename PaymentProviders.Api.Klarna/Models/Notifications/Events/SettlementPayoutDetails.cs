using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The payout of a settlement.</summary>
public class SettlementPayoutDetails
{
	[JsonProperty("payout_id")]
	public string? PayoutId { get; set; }

	[JsonProperty("paid_out_at")]
	public string? PaidOutAt { get; set; }

	[JsonProperty("payout_bank_account_reference")]
	public string? PayoutBankAccountReference { get; set; }

	[JsonProperty("payment_reference")]
	public string? PaymentReference { get; set; }
}
