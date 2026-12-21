using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeDetailsBaseChargeback
{
    [JsonProperty("payment_chargeback_id")]
    public string? PaymentChargebackId { get; set; }

    [JsonProperty("chargeback_amount")]
    public long? ChargebackAmount { get; set; }

    [JsonProperty("chargeback_reversal_amount")]
    public long? ChargebackReversalAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
