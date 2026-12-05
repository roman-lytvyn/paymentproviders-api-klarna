using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class SessionResponseV1
{
    [JsonProperty("authorization_token")]
    public string? AuthorizationToken { get; set; }

    [JsonProperty("customer")]
    public CustomerV1? Customer { get; set; }

    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    [JsonProperty("klarna_reference")]
    public string? KlarnaReference { get; set; }

    [JsonProperty("manual_identification")]
    public MerchantManualIdentificationV1? ManualIdentification { get; set; }

    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    [JsonProperty("session_id")]
    public string? SessionId { get; set; }

    /// <seealso cref="SessionResponseV1Status"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
