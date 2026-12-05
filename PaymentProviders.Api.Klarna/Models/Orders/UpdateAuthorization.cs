using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class UpdateAuthorization
{
    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("order_amount")]
    public long? OrderAmount { get; set; }

    [JsonProperty("order_lines")]
    public List<OrderLine>? OrderLines { get; set; }
}
