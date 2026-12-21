using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The arrival of a travel reservation.</summary>
public class PaymentRequestArrival
{
	[JsonProperty("arrival_airport")]
	public string? ArrivalAirport { get; set; }

	[JsonProperty("city")]
	public string? City { get; set; }

	[JsonProperty("country")]
	public string? Country { get; set; }
}
