using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PromiseRequest
{
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    [JsonProperty("cards")]
    public List<CardSpecification>? Cards { get; set; }
}
