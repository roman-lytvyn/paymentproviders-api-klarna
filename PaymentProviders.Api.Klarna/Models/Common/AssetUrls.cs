using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class AssetUrls
{
    [JsonProperty("descriptive")]
    public string? Descriptive { get; set; }

    [JsonProperty("standard")]
    public string? Standard { get; set; }
}
