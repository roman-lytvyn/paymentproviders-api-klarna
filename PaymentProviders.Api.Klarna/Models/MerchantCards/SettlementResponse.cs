using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class SettlementResponse
{
    [JsonProperty("settlement_id")]
    public string? SettlementId { get; set; }

    [JsonProperty("promise_id")]
    public string? PromiseId { get; set; }

    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    [JsonProperty("cards")]
    public List<Card>? Cards { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }
}
