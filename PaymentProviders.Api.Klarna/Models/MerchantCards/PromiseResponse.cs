using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PromiseResponse
{
    [JsonProperty("promise_id")]
    public string? PromiseId { get; set; }

    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    [JsonProperty("cards")]
    public List<CardSpecification>? Cards { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    [JsonProperty("expire_at")]
    public string? ExpireAt { get; set; }
}
