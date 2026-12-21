using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>Where the payment request is made.</summary>
public class PaymentRequestPointOfCheckout
{
	[JsonProperty("store_id")]
	public string? StoreId { get; set; }

	[JsonProperty("store_reference")]
	public string? StoreReference { get; set; }

	[JsonProperty("store")]
	public PaymentRequestStore? Store { get; set; }
}
