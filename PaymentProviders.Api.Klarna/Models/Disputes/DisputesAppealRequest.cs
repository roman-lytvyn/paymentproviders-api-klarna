using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class DisputesAppealRequest
{
    [JsonProperty("additional_information")]
    public string? AdditionalInformation { get; set; }

    [JsonProperty("attachments")]
    public List<PaymentDisputeAttachment>? Attachments { get; set; }
}
