using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The payload of <c>partner.account.change.*</c>.</summary>
public class PartnerAccountChangeEvent
{
	[JsonProperty("account_reference")]
	public string? AccountReference { get; set; }

	[JsonProperty("change_id")]
	public string? ChangeId { get; set; }

	[JsonProperty("changes")]
	public List<PartnerAccountFieldChange>? Changes { get; set; }

	[JsonProperty("created_at")]
	public string? CreatedAt { get; set; }

	[JsonProperty("created_by_account_id")]
	public string? CreatedByAccountId { get; set; }
}
