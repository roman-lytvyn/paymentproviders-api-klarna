using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class Addon
{
    [JsonProperty("external_id")]
    public string? ExternalId { get; set; }

    [JsonProperty("price")]
    public long? Price { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("user_input")]
    public string? UserInput { get; set; }
}
