using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class CancelOrderRequestStatusCancelled
{
    [JsonProperty("status")]
    public string? Status { get; set; }
}
