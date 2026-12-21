using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeRepresentment
{
    /// <seealso cref="PaymentDisputeRepresentmentState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    [JsonProperty("previous_state")]
    public string? PreviousState { get; set; }

    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    [JsonProperty("request")]
    public PaymentDisputeRepresentmentRequest? Request { get; set; }

    [JsonProperty("partner_evidence")]
    public PaymentDisputeRepresentmentPartnerEvidence? PartnerEvidence { get; set; }
}
