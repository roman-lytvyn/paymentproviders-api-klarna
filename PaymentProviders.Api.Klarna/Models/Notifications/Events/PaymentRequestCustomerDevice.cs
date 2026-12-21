using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The device the customer pays from.</summary>
public class PaymentRequestCustomerDevice
{
	[JsonProperty("app_identifier")]
	public string? AppIdentifier { get; set; }

	[JsonProperty("device_identifier")]
	public string? DeviceIdentifier { get; set; }

	[JsonProperty("user_agent")]
	public string? UserAgent { get; set; }

	[JsonProperty("ip_address")]
	public string? IpAddress { get; set; }

	[JsonProperty("geolocation")]
	public PaymentRequestGeolocation? Geolocation { get; set; }
}
