using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class Subscription
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <seealso cref="SubscriptionInterval"/>
    [JsonProperty("interval")]
    public string? Interval { get; set; }

    [JsonProperty("interval_count")]
    public long? IntervalCount { get; set; }
}
