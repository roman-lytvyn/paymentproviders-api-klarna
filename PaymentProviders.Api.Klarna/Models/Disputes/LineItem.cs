using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class LineItem
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("total_amount")]
    public long? TotalAmount { get; set; }

    [JsonProperty("total_tax_amount")]
    public long? TotalTaxAmount { get; set; }

    [JsonProperty("unit_price")]
    public long? UnitPrice { get; set; }

    [JsonProperty("product_url")]
    public string? ProductUrl { get; set; }

    [JsonProperty("image_url")]
    public string? ImageUrl { get; set; }

    [JsonProperty("product_identifier")]
    public string? ProductIdentifier { get; set; }

    [JsonProperty("line_item_reference")]
    public string? LineItemReference { get; set; }
}
