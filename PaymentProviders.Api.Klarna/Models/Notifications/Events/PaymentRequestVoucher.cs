using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>A voucher sold with a payment request.</summary>
public class PaymentRequestVoucher
{
	[JsonProperty("voucher_name")]
	public string? VoucherName { get; set; }

	[JsonProperty("voucher_type")]
	public string? VoucherType { get; set; }

	[JsonProperty("voucher_company")]
	public string? VoucherCompany { get; set; }

	[JsonProperty("starts_at")]
	public string? StartsAt { get; set; }

	[JsonProperty("ends_at")]
	public string? EndsAt { get; set; }

	[JsonProperty("affiliate_name")]
	public string? AffiliateName { get; set; }
}
