using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class CaptureObject
{
    [JsonProperty("captured_amount")]
    public long? CapturedAmount { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("order_lines")]
    public List<OrderLine>? OrderLines { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("shipping_delay")]
    public long? ShippingDelay { get; set; }

    [JsonProperty("shipping_info")]
    public List<ShippingInfo>? ShippingInfo { get; set; }
}
