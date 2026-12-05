using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaginationResponse
{
    [JsonProperty("last_item")]
    public string? LastItem { get; set; }

    [JsonProperty("first_item")]
    public string? FirstItem { get; set; }

    [JsonProperty("count")]
    public long? Count { get; set; }

    [JsonProperty("total")]
    public long? Total { get; set; }

    [JsonProperty("_links")]
    public PaginationResponseLinks? Links { get; set; }
}
