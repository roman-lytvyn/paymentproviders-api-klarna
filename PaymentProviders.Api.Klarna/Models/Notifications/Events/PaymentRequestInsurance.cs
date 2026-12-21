using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>An insurance sold with a payment request.</summary>
public class PaymentRequestInsurance
{
	[JsonProperty("insurance_type")]
	public string? InsuranceType { get; set; }

	[JsonProperty("insurance_company_name")]
	public string? InsuranceCompanyName { get; set; }

	[JsonProperty("price")]
	public long? Price { get; set; }

	[JsonProperty("currency")]
	public string? Currency { get; set; }
}
