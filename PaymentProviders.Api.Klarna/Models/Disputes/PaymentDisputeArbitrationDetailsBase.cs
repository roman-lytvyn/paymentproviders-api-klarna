using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeArbitrationDetailsBase
{
    /// <seealso cref="ArbitrationPreliminaryOutcome"/>
    [JsonProperty("preliminary_outcome")]
    public string? PreliminaryOutcome { get; set; }

    [JsonProperty("preliminary_outcome_detailed")]
    public string? PreliminaryOutcomeDetailed { get; set; }

    [JsonProperty("arbitration_request")]
    public PaymentDisputeArbitrationRequest? ArbitrationRequest { get; set; }
}
