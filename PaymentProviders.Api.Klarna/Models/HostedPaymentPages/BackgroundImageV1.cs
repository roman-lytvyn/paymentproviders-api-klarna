using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class BackgroundImageV1
{
    [JsonProperty("url")]
    public string? Url { get; set; }

    [JsonProperty("width")]
    public long? Width { get; set; }
}
