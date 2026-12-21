using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class CustomerTokenOrder
{
    [JsonProperty("attachment")]
    public Attachment? Attachment { get; set; }

    [JsonProperty("auto_capture")]
    public bool? AutoCapture { get; set; }

    [JsonProperty("merchant_data")]
    public string? MerchantData { get; set; }

    [JsonProperty("merchant_reference1")]
    public string? MerchantReference1 { get; set; }

    [JsonProperty("merchant_reference2")]
    public string? MerchantReference2 { get; set; }

    [JsonProperty("merchant_urls")]
    public MerchantUrls? MerchantUrls { get; set; }

    [JsonProperty("order_amount")]
    public long? OrderAmount { get; set; }

    [JsonProperty("order_lines")]
    public List<OrderLine>? OrderLines { get; set; }

    [JsonProperty("order_tax_amount")]
    public long? OrderTaxAmount { get; set; }

    /// <seealso cref="KlarnaCurrencies"/>
    [JsonProperty("purchase_currency")]
    public string? PurchaseCurrency { get; set; }

    [JsonProperty("shipping_address")]
    public Address? ShippingAddress { get; set; }

    [JsonProperty("usage")]
    public string? Usage { get; set; }

    /// <seealso cref="CustomerTokenOrderStepUp"/>
    [JsonProperty("step_up")]
    public string? StepUp { get; set; }
}
