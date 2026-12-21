using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class CustomerReadCreateToken
{
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }

    [JsonProperty("gender")]
    public string? Gender { get; set; }
}
