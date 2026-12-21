using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>A passenger or guest.</summary>
public class PaymentRequestPerson
{
	[JsonProperty("given_name")]
	public string? GivenName { get; set; }

	[JsonProperty("family_name")]
	public string? FamilyName { get; set; }
}
