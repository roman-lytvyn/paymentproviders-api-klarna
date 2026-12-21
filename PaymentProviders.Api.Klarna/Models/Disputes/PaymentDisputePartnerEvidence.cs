using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputePartnerEvidence
{
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    [JsonProperty("additional_information")]
    public string? AdditionalInformation { get; set; }

    [JsonProperty("partner_proposed_refund_amount")]
    public long? PartnerProposedRefundAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("attachments")]
    public List<PaymentDisputePartnerEvidenceAttachmentsItem>? Attachments { get; set; }
}
