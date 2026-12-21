using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentMethodCategory
{
    [JsonProperty("asset_urls")]
    public AssetUrls? AssetUrls { get; set; }

    [JsonProperty("identifier")]
    public string? Identifier { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }
}
