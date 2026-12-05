using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class CarrierProduct
{
    [JsonProperty("identifier")]
    public string? Identifier { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }
}
