using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeRepresentmentRequest
{
    [JsonProperty("additional_information")]
    public string? AdditionalInformation { get; set; }

    [JsonProperty("requested_at")]
    public string? RequestedAt { get; set; }
}
