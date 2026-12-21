using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class RefundObject
{
    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("order_lines")]
    public List<OrderLine>? OrderLines { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("refunded_amount")]
    public long? RefundedAmount { get; set; }
}
