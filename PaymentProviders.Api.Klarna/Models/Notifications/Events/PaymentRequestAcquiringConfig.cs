using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The acquiring settings of a payment request.</summary>
public class PaymentRequestAcquiringConfig
{
	[JsonProperty("merchant_category_code")]
	public string? MerchantCategoryCode { get; set; }

	[JsonProperty("payment_acquiring_account_id")]
	public string? PaymentAcquiringAccountId { get; set; }

	[JsonProperty("payment_account_id")]
	public string? PaymentAccountId { get; set; }
}
