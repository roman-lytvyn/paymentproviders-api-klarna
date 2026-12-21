using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The shipping data a payment request collects.</summary>
public class PaymentRequestCollectShippingData
{
	[JsonProperty("scopes")]
	public List<string>? Scopes { get; set; }

	[JsonProperty("supported_countries")]
	public List<string>? SupportedCountries { get; set; }
}
