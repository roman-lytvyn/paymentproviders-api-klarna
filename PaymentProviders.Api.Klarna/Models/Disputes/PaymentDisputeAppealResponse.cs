using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeAppealResponse
{
    /// <seealso cref="PaymentDisputeAppealResponseState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    [JsonProperty("additional_information")]
    public string? AdditionalInformation { get; set; }
}
