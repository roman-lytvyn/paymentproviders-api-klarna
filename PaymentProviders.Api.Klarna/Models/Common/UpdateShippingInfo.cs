using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class UpdateShippingInfo
{
    [JsonProperty("shipping_info")]
    public List<ShippingInfo>? ShippingInfo { get; set; }
}
