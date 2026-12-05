using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class CancelOrderRequestStatus
{
    /// <seealso cref="CancelOrderRequestStatusStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("check_after")]
    public string? CheckAfter { get; set; }

    /// <seealso cref="CancelOrderRequestStatusReasonCode"/>
    [JsonProperty("reason_code")]
    public string? ReasonCode { get; set; }

    [JsonProperty("reason_message")]
    public string? ReasonMessage { get; set; }
}
