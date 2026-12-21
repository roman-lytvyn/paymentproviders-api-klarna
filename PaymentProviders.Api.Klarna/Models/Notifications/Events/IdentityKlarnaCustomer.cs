using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The Klarna customer behind an identity request.</summary>
public class IdentityKlarnaCustomer
{
	[JsonProperty("customer_profile")]
	public IdentityCustomerProfile? CustomerProfile { get; set; }

	[JsonProperty("customer_token")]
	public string? CustomerToken { get; set; }

	[JsonProperty("customer_token_reference")]
	public string? CustomerTokenReference { get; set; }
}
