using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeBodyStateContext
{
    [JsonProperty("representment")]
    public PaymentDisputeRepresentment? Representment { get; set; }

    [JsonProperty("partner_evidence")]
    public PaymentDisputePartnerEvidence? PartnerEvidence { get; set; }

    [JsonProperty("arbitration_expires_at")]
    public string? ArbitrationExpiresAt { get; set; }

    /// <seealso cref="DisputeOutcome"/>
    [JsonProperty("dispute_outcome")]
    public string? DisputeOutcome { get; set; }

    [JsonProperty("dispute_outcome_detailed")]
    public string? DisputeOutcomeDetailed { get; set; }

    [JsonProperty("closed_at")]
    public string? ClosedAt { get; set; }

    [JsonProperty("dispute_outcome_explanation")]
    public string? DisputeOutcomeExplanation { get; set; }
}
