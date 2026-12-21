using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class UpdateConsumer
{
    [JsonProperty("shipping_address")]
    public Address? ShippingAddress { get; set; }
}
