using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>How a shipment is delivered.</summary>
public class PaymentRequestShippingOption
{
	[JsonProperty("shipping_type")]
	public string? ShippingType { get; set; }

	[JsonProperty("shipping_type_attributes")]
	public List<string>? ShippingTypeAttributes { get; set; }

	[JsonProperty("shipping_carrier")]
	public string? ShippingCarrier { get; set; }
}
