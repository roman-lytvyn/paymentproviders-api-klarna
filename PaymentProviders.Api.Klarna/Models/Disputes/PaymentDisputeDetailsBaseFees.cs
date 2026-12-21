using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeDetailsBaseFees
{
    [JsonProperty("dispute_fee_amount")]
    public long? DisputeFeeAmount { get; set; }

    [JsonProperty("appeal_fee_amount")]
    public long? AppealFeeAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
