using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class AddressLocation
{
    [JsonProperty("city")]
    public string? City { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    [JsonProperty("region")]
    public string? Region { get; set; }

    [JsonProperty("street_address")]
    public string? StreetAddress { get; set; }

    [JsonProperty("street_address__2")]
    public string? StreetAddress2 { get; set; }
}
