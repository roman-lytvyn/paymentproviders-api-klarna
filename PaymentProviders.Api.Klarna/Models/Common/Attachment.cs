using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class Attachment
{
    [JsonProperty("body")]
    public string? Body { get; set; }

    [JsonProperty("content_type")]
    public string? ContentType { get; set; }
}
