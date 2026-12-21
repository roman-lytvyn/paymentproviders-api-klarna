using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class Pagination
{
    [JsonProperty("count")]
    public long? Count { get; set; }

    [JsonProperty("total")]
    public long? Total { get; set; }

    [JsonProperty("next")]
    public string? Next { get; set; }

    [JsonProperty("prev")]
    public string? Prev { get; set; }

    [JsonProperty("offset")]
    public long? Offset { get; set; }
}
