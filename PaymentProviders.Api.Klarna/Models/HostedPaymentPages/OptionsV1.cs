using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class OptionsV1
{
    [JsonProperty("background_images")]
    public List<BackgroundImageV1>? BackgroundImages { get; set; }

    [JsonProperty("logo_url")]
    public string? LogoUrl { get; set; }

    [JsonProperty("page_title")]
    public string? PageTitle { get; set; }

    /// <seealso cref="OptionsV1PaymentMethodCategories"/>
    [JsonProperty("payment_method_categories")]
    public List<string>? PaymentMethodCategories { get; set; }

    /// <seealso cref="OptionsV1PaymentMethodCategory"/>
    [JsonProperty("payment_method_category")]
    public string? PaymentMethodCategory { get; set; }

    /// <seealso cref="OptionsV1PlaceOrderMode"/>
    [JsonProperty("place_order_mode")]
    public string? PlaceOrderMode { get; set; }

    /// <seealso cref="OptionsV1PurchaseType"/>
    [JsonProperty("purchase_type")]
    public string? PurchaseType { get; set; }

    [JsonProperty("show_subtotal_detail")]
    public string? ShowSubtotalDetail { get; set; }
}
