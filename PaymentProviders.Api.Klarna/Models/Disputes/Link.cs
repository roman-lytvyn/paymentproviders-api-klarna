using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class Link
{
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <seealso cref="LinkMethod"/>
    [JsonProperty("method")]
    public string? Method { get; set; }

    [JsonProperty("rel")]
    public string? Rel { get; set; }
}
