using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class DistributionModuleV1
{
    [JsonProperty("generation_url")]
    public string? GenerationUrl { get; set; }

    [JsonProperty("standalone_url")]
    public string? StandaloneUrl { get; set; }

    [JsonProperty("token")]
    public string? Token { get; set; }
}
