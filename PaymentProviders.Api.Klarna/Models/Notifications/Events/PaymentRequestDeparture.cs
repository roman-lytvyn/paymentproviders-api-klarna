using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The departure of a travel reservation.</summary>
public class PaymentRequestDeparture
{
	[JsonProperty("departure_airport")]
	public string? DepartureAirport { get; set; }

	[JsonProperty("departs_at")]
	public string? DepartsAt { get; set; }

	[JsonProperty("city")]
	public string? City { get; set; }

	[JsonProperty("country")]
	public string? Country { get; set; }
}
