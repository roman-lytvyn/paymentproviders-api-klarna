using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PromiseCreatedResponse
{
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    [JsonProperty("promise_id")]
    public string? PromiseId { get; set; }
}
