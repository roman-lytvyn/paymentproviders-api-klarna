using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class SettlementRequest
{
    [JsonProperty("promise_id")]
    public string? PromiseId { get; set; }

    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    [JsonProperty("key_id")]
    public string? KeyId { get; set; }
}
