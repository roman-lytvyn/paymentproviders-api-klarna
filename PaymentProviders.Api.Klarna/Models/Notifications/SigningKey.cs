using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>A signing key as Klarna returns it when it is created. This is the only time the key itself is shown.</summary>
public class SigningKey
{
	[JsonProperty("signing_key_id")]
	public string? SigningKeyId { get; set; }

	/// <summary>The secret that signs the webhooks of this key; keep it, Klarna cannot show it again.</summary>
	[JsonProperty("signing_key")]
	public string? Key { get; set; }

	[JsonProperty("created_at")]
	public string? CreatedAt { get; set; }
}
