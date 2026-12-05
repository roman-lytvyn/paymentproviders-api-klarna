using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class SelfOnboardPartnerRequestPayload
{
    [JsonProperty("client_id")]
    public string? ClientId { get; set; }
}
