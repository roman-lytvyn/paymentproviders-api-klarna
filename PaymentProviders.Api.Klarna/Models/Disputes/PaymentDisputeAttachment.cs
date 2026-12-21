using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeAttachment
{
    [JsonProperty("payment_dispute_attachment_id")]
    public string? PaymentDisputeAttachmentId { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }
}
