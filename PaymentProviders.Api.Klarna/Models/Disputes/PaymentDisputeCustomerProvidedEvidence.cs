using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeCustomerProvidedEvidence
{
    [JsonProperty("payment_dispute_customer_evidence_id")]
    public string? PaymentDisputeCustomerEvidenceId { get; set; }

    [JsonProperty("attachment")]
    public PaymentDisputeCustomerAttachment? Attachment { get; set; }
}
