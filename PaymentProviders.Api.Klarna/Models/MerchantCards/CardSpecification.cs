using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class CardSpecification
{
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("fund_amount")]
    public long? FundAmount { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
