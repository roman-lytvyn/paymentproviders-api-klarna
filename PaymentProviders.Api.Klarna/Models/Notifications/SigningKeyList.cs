using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class SigningKeyList
{
	[JsonProperty("signing_keys")]
	public List<SigningKeyInfo>? SigningKeys { get; set; }
}
