using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The last login of a customer account.</summary>
public class PaymentRequestLastLogin
{
	[JsonProperty("occurred_at")]
	public string? OccurredAt { get; set; }

	[JsonProperty("login_method")]
	public string? LoginMethod { get; set; }
}
