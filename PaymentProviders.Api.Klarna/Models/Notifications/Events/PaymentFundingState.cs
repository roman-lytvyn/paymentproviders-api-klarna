using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The funding of a transaction.</summary>
public class PaymentFundingState
{
	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("state")]
	public string? State { get; set; }
}
