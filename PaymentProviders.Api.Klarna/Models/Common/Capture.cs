using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class Capture
{
    [JsonProperty("billing_address")]
    public Address? BillingAddress { get; set; }

    [JsonProperty("capture_id")]
    public string? CaptureId { get; set; }

    [JsonProperty("captured_amount")]
    public long? CapturedAmount { get; set; }

    [JsonProperty("captured_at")]
    public string? CapturedAt { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("klarna_reference")]
    public string? KlarnaReference { get; set; }

    [JsonProperty("order_lines")]
    public List<OrderLine>? OrderLines { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("refunded_amount")]
    public long? RefundedAmount { get; set; }

    [JsonProperty("shipping_address")]
    public Address? ShippingAddress { get; set; }

    [JsonProperty("shipping_info")]
    public List<ShippingInfo>? ShippingInfo { get; set; }
}
