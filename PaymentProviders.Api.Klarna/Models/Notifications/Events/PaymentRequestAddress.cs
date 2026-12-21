using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>A postal address in a payment request.</summary>
public class PaymentRequestAddress
{
	[JsonProperty("street_address")]
	public string? StreetAddress { get; set; }

	[JsonProperty("street_address2")]
	public string? StreetAddress2 { get; set; }

	[JsonProperty("postal_code")]
	public string? PostalCode { get; set; }

	[JsonProperty("city")]
	public string? City { get; set; }

	[JsonProperty("region")]
	public string? Region { get; set; }

	[JsonProperty("country")]
	public string? Country { get; set; }
}
