using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>A link to a settlement resource.</summary>
public class SettlementLink
{
	[JsonProperty("href")]
	public string? Href { get; set; }

	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("rel")]
	public string? Rel { get; set; }
}
