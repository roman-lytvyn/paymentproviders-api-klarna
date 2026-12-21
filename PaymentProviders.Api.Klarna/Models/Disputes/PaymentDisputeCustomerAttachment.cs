using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeCustomerAttachment
{
    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("mime_type")]
    public string? MimeType { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }
}
