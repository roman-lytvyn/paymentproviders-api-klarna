using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class DistributionRequestV1
{
    [JsonProperty("contact_information")]
    public DistributionContactV1? ContactInformation { get; set; }

    /// <seealso cref="DistributionRequestV1Method"/>
    [JsonProperty("method")]
    public string? Method { get; set; }

    [JsonProperty("template")]
    public string? Template { get; set; }
}
