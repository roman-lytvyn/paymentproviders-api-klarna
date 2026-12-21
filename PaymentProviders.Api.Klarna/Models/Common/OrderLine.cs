using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class OrderLine
{
    [JsonProperty("image_url")]
    public string? ImageUrl { get; set; }

    [JsonProperty("merchant_data")]
    public string? MerchantData { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("product_identifiers")]
    public ProductIdentifiers? ProductIdentifiers { get; set; }

    [JsonProperty("product_url")]
    public string? ProductUrl { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("quantity_unit")]
    public string? QuantityUnit { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("tax_rate")]
    public long? TaxRate { get; set; }

    [JsonProperty("total_amount")]
    public long? TotalAmount { get; set; }

    [JsonProperty("total_discount_amount")]
    public long? TotalDiscountAmount { get; set; }

    [JsonProperty("total_tax_amount")]
    public long? TotalTaxAmount { get; set; }

    /// <seealso cref="OrderLineType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("unit_price")]
    public long? UnitPrice { get; set; }

    [JsonProperty("subscription")]
    public Subscription? Subscription { get; set; }
}
