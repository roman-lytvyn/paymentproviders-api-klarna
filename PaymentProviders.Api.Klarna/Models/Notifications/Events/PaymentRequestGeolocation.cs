using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>Where the customer device is.</summary>
public class PaymentRequestGeolocation
{
	[JsonProperty("country")]
	public string? Country { get; set; }

	[JsonProperty("latitude")]
	public double? Latitude { get; set; }

	[JsonProperty("longitude")]
	public double? Longitude { get; set; }
}
