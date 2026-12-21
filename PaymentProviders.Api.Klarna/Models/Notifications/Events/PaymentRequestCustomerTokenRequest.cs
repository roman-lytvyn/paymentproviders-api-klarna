using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The customer token a payment request asks for.</summary>
public class PaymentRequestCustomerTokenRequest
{
	[JsonProperty("scopes")]
	public List<string>? Scopes { get; set; }

	[JsonProperty("customer_token_reference")]
	public string? CustomerTokenReference { get; set; }
}
