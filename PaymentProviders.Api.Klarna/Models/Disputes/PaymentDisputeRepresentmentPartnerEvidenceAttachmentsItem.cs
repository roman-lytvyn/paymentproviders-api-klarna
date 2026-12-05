using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeRepresentmentPartnerEvidenceAttachmentsItem
{
    [JsonProperty("payment_dispute_attachment_id")]
    public string? PaymentDisputeAttachmentId { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("mime_type")]
    public string? MimeType { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }
}
