using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class ShippingInfo
{
    [JsonProperty("return_shipping_company")]
    public string? ReturnShippingCompany { get; set; }

    [JsonProperty("return_tracking_number")]
    public string? ReturnTrackingNumber { get; set; }

    [JsonProperty("return_tracking_uri")]
    public string? ReturnTrackingUri { get; set; }

    [JsonProperty("shipping_company")]
    public string? ShippingCompany { get; set; }

    [JsonProperty("shipping_method")]
    public string? ShippingMethod { get; set; }

    [JsonProperty("tracking_number")]
    public string? TrackingNumber { get; set; }

    [JsonProperty("tracking_uri")]
    public string? TrackingUri { get; set; }
}
