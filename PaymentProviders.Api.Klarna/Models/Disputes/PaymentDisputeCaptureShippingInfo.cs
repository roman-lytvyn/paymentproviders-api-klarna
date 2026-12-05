using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeCaptureShippingInfo
{
    [JsonProperty("tracking_id")]
    public string? TrackingId { get; set; }

    [JsonProperty("shipping_carrier")]
    public string? ShippingCarrier { get; set; }
}
