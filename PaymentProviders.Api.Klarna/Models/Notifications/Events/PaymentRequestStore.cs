using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The store of a point of checkout.</summary>
public class PaymentRequestStore
{
	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("url")]
	public string? Url { get; set; }
}
