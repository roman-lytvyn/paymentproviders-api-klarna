using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The host of a lodging reservation.</summary>
public class PaymentRequestLodgingHost
{
	[JsonProperty("host_reference")]
	public string? HostReference { get; set; }

	[JsonProperty("host_type")]
	public string? HostType { get; set; }

	[JsonProperty("country_of_domicile")]
	public string? CountryOfDomicile { get; set; }

	[JsonProperty("registered_at")]
	public string? RegisteredAt { get; set; }

	[JsonProperty("number_of_reservations")]
	public int? NumberOfReservations { get; set; }
}
