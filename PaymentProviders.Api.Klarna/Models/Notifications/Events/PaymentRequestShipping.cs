using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>One shipment of a payment request.</summary>
public class PaymentRequestShipping
{
	[JsonProperty("recipient")]
	public PaymentRequestRecipient? Recipient { get; set; }

	[JsonProperty("address")]
	public PaymentRequestAddress? Address { get; set; }

	[JsonProperty("shipping_option")]
	public PaymentRequestShippingOption? ShippingOption { get; set; }

	[JsonProperty("shipping_reference")]
	public string? ShippingReference { get; set; }
}
