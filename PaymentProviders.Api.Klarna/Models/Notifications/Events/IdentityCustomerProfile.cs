using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The profile of a Klarna customer.</summary>
public class IdentityCustomerProfile
{
	[JsonProperty("customer_id")]
	public string? CustomerId { get; set; }

	[JsonProperty("given_name")]
	public string? GivenName { get; set; }

	[JsonProperty("family_name")]
	public string? FamilyName { get; set; }

	[JsonProperty("email")]
	public string? Email { get; set; }

	[JsonProperty("email_verified")]
	public bool? EmailVerified { get; set; }

	[JsonProperty("country")]
	public string? Country { get; set; }
}
