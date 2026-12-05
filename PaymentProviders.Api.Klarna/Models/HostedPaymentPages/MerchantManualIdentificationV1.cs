using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class MerchantManualIdentificationV1
{
    [JsonProperty("challenge")]
    public string? Challenge { get; set; }

    [JsonProperty("customer")]
    public CustomerV1? Customer { get; set; }

    [JsonProperty("customer_obfuscated")]
    public CustomerV1? CustomerObfuscated { get; set; }

    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }
}
