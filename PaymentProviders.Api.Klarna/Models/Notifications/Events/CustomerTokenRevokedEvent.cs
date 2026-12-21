using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The payload of <c>identity.customer-token.state-change.revoked</c>.</summary>
public class CustomerTokenRevokedEvent
{
	[JsonProperty("customer_token")]
	public string? CustomerToken { get; set; }

	[JsonProperty("customer_token_reference")]
	public string? CustomerTokenReference { get; set; }
}
