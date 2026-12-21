using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeRepresentmentPartnerEvidence
{
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    [JsonProperty("additional_information")]
    public string? AdditionalInformation { get; set; }

    [JsonProperty("attachments")]
    public List<PaymentDisputeRepresentmentPartnerEvidenceAttachmentsItem>? Attachments { get; set; }
}
