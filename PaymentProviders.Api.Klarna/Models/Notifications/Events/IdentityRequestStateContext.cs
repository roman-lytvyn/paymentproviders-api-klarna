using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>What a completed identity request produced.</summary>
public class IdentityRequestStateContext
{
	[JsonProperty("klarna_customer")]
	public IdentityKlarnaCustomer? KlarnaCustomer { get; set; }

	[JsonProperty("klarna_network_session_token")]
	public string? KlarnaNetworkSessionToken { get; set; }
}
