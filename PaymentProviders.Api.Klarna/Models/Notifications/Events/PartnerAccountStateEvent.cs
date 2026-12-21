using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The payload of <c>partner.account.state-change.*</c>.</summary>
public class PartnerAccountStateEvent
{
	[JsonProperty("account_reference")]
	public string? AccountReference { get; set; }

	[JsonProperty("state")]
	public string? State { get; set; }

	[JsonProperty("previous_state")]
	public string? PreviousState { get; set; }
}
