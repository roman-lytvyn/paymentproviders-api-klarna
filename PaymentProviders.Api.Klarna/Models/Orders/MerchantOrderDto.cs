using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class MerchantOrderDto
{
    [JsonProperty("billing_address")]
    public Address? BillingAddress { get; set; }

    [JsonProperty("captured_amount")]
    public long? CapturedAmount { get; set; }

    [JsonProperty("captures")]
    public List<Capture>? Captures { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    [JsonProperty("customer")]
    public Customer? Customer { get; set; }

    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <seealso cref="OrderFraudStatus"/>
    [JsonProperty("fraud_status")]
    public string? FraudStatus { get; set; }

    [JsonProperty("initial_payment_method")]
    public InitialPaymentMethodDto? InitialPaymentMethod { get; set; }

    [JsonProperty("klarna_reference")]
    public string? KlarnaReference { get; set; }

    /// <seealso cref="KlarnaLocales"/>
    [JsonProperty("locale")]
    public string? Locale { get; set; }

    [JsonProperty("merchant_data")]
    public string? MerchantData { get; set; }

    [JsonProperty("merchant_reference1")]
    public string? MerchantReference1 { get; set; }

    [JsonProperty("merchant_reference2")]
    public string? MerchantReference2 { get; set; }

    [JsonProperty("order_amount")]
    public long? OrderAmount { get; set; }

    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    [JsonProperty("order_lines")]
    public List<OrderLine>? OrderLines { get; set; }

    [JsonProperty("original_order_amount")]
    public long? OriginalOrderAmount { get; set; }

    /// <seealso cref="KlarnaCountries"/>
    [JsonProperty("purchase_country")]
    public string? PurchaseCountry { get; set; }

    /// <seealso cref="KlarnaCurrencies"/>
    [JsonProperty("purchase_currency")]
    public string? PurchaseCurrency { get; set; }

    [JsonProperty("refunded_amount")]
    public long? RefundedAmount { get; set; }

    [JsonProperty("refunds")]
    public List<Refund>? Refunds { get; set; }

    [JsonProperty("remaining_authorized_amount")]
    public long? RemainingAuthorizedAmount { get; set; }

    [JsonProperty("selected_shipping_option")]
    public SelectedShippingOptionDto? SelectedShippingOption { get; set; }

    [JsonProperty("shipping_address")]
    public Address? ShippingAddress { get; set; }

    [JsonProperty("shipping_info")]
    public List<ShippingInfo>? ShippingInfo { get; set; }

    /// <seealso cref="MerchantOrderDtoStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
