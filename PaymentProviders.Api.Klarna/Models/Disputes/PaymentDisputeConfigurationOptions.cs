using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeConfigurationOptions
{
    /// <seealso cref="PaymentDisputeConfigurationOptionsHoldPolicy"/>
    [JsonProperty("hold_policy")]
    public string? HoldPolicy { get; set; }
}
