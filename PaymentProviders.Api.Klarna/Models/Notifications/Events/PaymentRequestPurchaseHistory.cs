using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The purchase history of a customer account for one payment method.</summary>
public class PaymentRequestPurchaseHistory
{
	[JsonProperty("number_of_purchases")]
	public int? NumberOfPurchases { get; set; }

	[JsonProperty("number_of_paid_purchases")]
	public int? NumberOfPaidPurchases { get; set; }

	[JsonProperty("number_of_disputed_purchases")]
	public int? NumberOfDisputedPurchases { get; set; }

	[JsonProperty("total_amount")]
	public long? TotalAmount { get; set; }

	[JsonProperty("currency")]
	public string? Currency { get; set; }

	[JsonProperty("payment_method")]
	public string? PaymentMethod { get; set; }

	[JsonProperty("first_purchase_at")]
	public string? FirstPurchaseAt { get; set; }

	[JsonProperty("last_purchase_at")]
	public string? LastPurchaseAt { get; set; }
}
