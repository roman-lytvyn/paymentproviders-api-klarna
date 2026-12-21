using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

/// <summary>A signing key as it is listed, without the secret.</summary>
public class SigningKeyInfo
{
	[JsonProperty("signing_key_id")]
	public string? SigningKeyId { get; set; }

	/// <summary>Whether a webhook uses the key.</summary>
	[JsonProperty("in_use")]
	public bool? InUse { get; set; }

	[JsonProperty("created_at")]
	public string? CreatedAt { get; set; }
}
