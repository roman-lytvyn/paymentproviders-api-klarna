using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeRespondToEvidenceRequestPayload
{
    [JsonProperty("attachments")]
    public List<PaymentDisputeAttachment>? Attachments { get; set; }

    [JsonProperty("additional_information")]
    public string? AdditionalInformation { get; set; }

    [JsonProperty("partner_proposed_refund_amount")]
    public long? PartnerProposedRefundAmount { get; set; }
}
