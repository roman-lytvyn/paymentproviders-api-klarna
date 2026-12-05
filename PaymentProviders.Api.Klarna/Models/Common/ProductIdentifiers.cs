using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class ProductIdentifiers
{
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    [JsonProperty("category_path")]
    public string? CategoryPath { get; set; }

    [JsonProperty("global_trade_item_number")]
    public string? GlobalTradeItemNumber { get; set; }

    [JsonProperty("manufacturer_part_number")]
    public string? ManufacturerPartNumber { get; set; }

    [JsonProperty("color")]
    public string? Color { get; set; }

    [JsonProperty("size")]
    public string? Size { get; set; }
}
