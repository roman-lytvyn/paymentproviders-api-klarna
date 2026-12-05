using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeArbitrationRequest
{
    [JsonProperty("requested_at")]
    public string? RequestedAt { get; set; }

    [JsonProperty("additional_information")]
    public string? AdditionalInformation { get; set; }

    [JsonProperty("attachments")]
    public List<PaymentDisputeArbitrationRequestAttachment>? Attachments { get; set; }
}
