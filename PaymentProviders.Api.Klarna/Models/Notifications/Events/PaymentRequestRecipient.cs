using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The recipient of a shipment.</summary>
public class PaymentRequestRecipient
{
	[JsonProperty("given_name")]
	public string? GivenName { get; set; }

	[JsonProperty("family_name")]
	public string? FamilyName { get; set; }

	[JsonProperty("email")]
	public string? Email { get; set; }

	[JsonProperty("phone")]
	public string? Phone { get; set; }

	[JsonProperty("attention")]
	public string? Attention { get; set; }
}
