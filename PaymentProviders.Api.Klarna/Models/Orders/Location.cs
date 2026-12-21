using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class Location
{
    [JsonProperty("address")]
    public AddressLocation? Address { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("price")]
    public long? Price { get; set; }
}
