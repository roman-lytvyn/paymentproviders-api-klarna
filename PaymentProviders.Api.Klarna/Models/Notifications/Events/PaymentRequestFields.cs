using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The updatable fields of a payment request, as carried by <c>updated_fields</c> and <c>previous_fields</c>.</summary>
public class PaymentRequestFields
{
	[JsonProperty("currency")]
	public string? Currency { get; set; }

	[JsonProperty("amount")]
	public long? Amount { get; set; }

	[JsonProperty("payment_request_reference")]
	public string? PaymentRequestReference { get; set; }

	[JsonProperty("interoperability_data")]
	public string? InteroperabilityData { get; set; }

	[JsonProperty("supplementary_purchase_data")]
	public PaymentRequestSupplementaryData? SupplementaryPurchaseData { get; set; }

	[JsonProperty("request_customer_token")]
	public PaymentRequestCustomerTokenRequest? RequestCustomerToken { get; set; }

	[JsonProperty("payment_option_id")]
	public string? PaymentOptionId { get; set; }

	[JsonProperty("collect_shipping_data")]
	public PaymentRequestCollectShippingData? CollectShippingData { get; set; }

	[JsonProperty("collect_customer_profile")]
	public List<string>? CollectCustomerProfile { get; set; }

	[JsonProperty("acquiring_config")]
	public PaymentRequestAcquiringConfig? AcquiringConfig { get; set; }

	[JsonProperty("point_of_checkout")]
	public PaymentRequestPointOfCheckout? PointOfCheckout { get; set; }

	[JsonProperty("point_of_transaction")]
	public PaymentRequestPointOfTransaction? PointOfTransaction { get; set; }
}
