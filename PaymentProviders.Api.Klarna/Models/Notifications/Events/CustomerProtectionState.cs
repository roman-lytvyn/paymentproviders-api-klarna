using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The customer protection of a payment account.</summary>
public class CustomerProtectionState
{
	[JsonProperty("customer_protection_level")]
	public string? CustomerProtectionLevel { get; set; }
}
