using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class Timeslot
{
    [JsonProperty("cutoff")]
    public string? Cutoff { get; set; }

    [JsonProperty("end")]
    public string? End { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("price")]
    public long? Price { get; set; }

    [JsonProperty("start")]
    public string? Start { get; set; }
}
