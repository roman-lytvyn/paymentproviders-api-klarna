using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The payload of <c>partner.risk.payment-account.customer-protection.state-change</c>.</summary>
public class CustomerProtectionEvent
{
	[JsonProperty("payment_account_id")]
	public string? PaymentAccountId { get; set; }

	[JsonProperty("payment_account_reference")]
	public string? PaymentAccountReference { get; set; }

	[JsonProperty("state_change_reason")]
	public CustomerProtectionReason? StateChangeReason { get; set; }

	[JsonProperty("state")]
	public CustomerProtectionState? State { get; set; }
}
