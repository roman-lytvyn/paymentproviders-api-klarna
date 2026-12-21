using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The customer of a payment request.</summary>
public class PaymentRequestCustomer
{
	[JsonProperty("given_name")]
	public string? GivenName { get; set; }

	[JsonProperty("family_name")]
	public string? FamilyName { get; set; }

	[JsonProperty("email")]
	public string? Email { get; set; }

	[JsonProperty("phone")]
	public string? Phone { get; set; }

	[JsonProperty("address")]
	public PaymentRequestAddress? Address { get; set; }

	[JsonProperty("customer_accounts")]
	public List<PaymentRequestCustomerAccount>? CustomerAccounts { get; set; }

	[JsonProperty("customer_device")]
	public PaymentRequestCustomerDevice? CustomerDevice { get; set; }
}
