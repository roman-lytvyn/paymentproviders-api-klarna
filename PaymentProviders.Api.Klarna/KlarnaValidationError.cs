using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna;

/// <summary>One refused request parameter.</summary>
public class KlarnaValidationError
{
	[JsonProperty("parameter")]
	public string? Parameter { get; set; }

	[JsonProperty("reason")]
	public string? Reason { get; set; }

	[JsonProperty("doc_url")]
	public string? DocUrl { get; set; }
}
