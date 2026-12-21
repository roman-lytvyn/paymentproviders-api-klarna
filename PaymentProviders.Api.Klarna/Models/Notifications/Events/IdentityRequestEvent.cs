using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>The payload of <c>identity.request.state-change.*</c>.</summary>
public class IdentityRequestEvent
{
	[JsonProperty("identity_request_id")]
	public string? IdentityRequestId { get; set; }

	[JsonProperty("state")]
	public string? State { get; set; }

	[JsonProperty("previous_state")]
	public string? PreviousState { get; set; }

	[JsonProperty("expires_at")]
	public string? ExpiresAt { get; set; }

	[JsonProperty("created_at")]
	public string? CreatedAt { get; set; }

	[JsonProperty("updated_at")]
	public string? UpdatedAt { get; set; }

	[JsonProperty("state_context")]
	public IdentityRequestStateContext? StateContext { get; set; }
}
