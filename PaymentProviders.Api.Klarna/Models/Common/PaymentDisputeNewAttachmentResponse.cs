using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeNewAttachmentResponse
{
    [JsonProperty("payment_dispute_attachment_id")]
    public string? PaymentDisputeAttachmentId { get; set; }
}
