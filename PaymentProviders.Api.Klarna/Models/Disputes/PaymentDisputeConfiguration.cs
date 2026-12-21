using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeConfiguration
{
    /// <seealso cref="PaymentDisputeConfigurationBaseFramework"/>
    [JsonProperty("base_framework")]
    public string? BaseFramework { get; set; }

    [JsonProperty("options")]
    public PaymentDisputeConfigurationOptions? Options { get; set; }
}
