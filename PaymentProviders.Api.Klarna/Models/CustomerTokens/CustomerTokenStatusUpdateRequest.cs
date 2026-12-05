using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class CustomerTokenStatusUpdateRequest
{
    [JsonProperty("status")]
    public string? Status { get; set; }
}
