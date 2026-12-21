using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class SessionCreate
{
    /// <seealso cref="SessionCreateAcquiringChannel"/>
    [JsonProperty("acquiring_channel")]
    public string? AcquiringChannel { get; set; }

    [JsonProperty("attachment")]
    public Attachment? Attachment { get; set; }

    [JsonProperty("authorization_token")]
    public string? AuthorizationToken { get; set; }

    [JsonProperty("billing_address")]
    public Address? BillingAddress { get; set; }

    [JsonProperty("client_token")]
    public string? ClientToken { get; set; }

    [JsonProperty("custom_payment_method_ids")]
    public List<string>? CustomPaymentMethodIds { get; set; }

    [JsonProperty("customer")]
    public Customer? Customer { get; set; }

    [JsonProperty("design")]
    public string? Design { get; set; }

    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <seealso cref="KlarnaLocales"/>
    [JsonProperty("locale")]
    public string? Locale { get; set; }

    [JsonProperty("merchant_data")]
    public string? MerchantData { get; set; }

    [JsonProperty("merchant_reference1")]
    public string? MerchantReference1 { get; set; }

    [JsonProperty("merchant_reference2")]
    public string? MerchantReference2 { get; set; }

    [JsonProperty("merchant_urls")]
    public MerchantUrls? MerchantUrls { get; set; }

    [JsonProperty("options")]
    public Options? Options { get; set; }

    [JsonProperty("order_amount")]
    public long? OrderAmount { get; set; }

    [JsonProperty("order_lines")]
    public List<OrderLine>? OrderLines { get; set; }

    [JsonProperty("order_tax_amount")]
    public long? OrderTaxAmount { get; set; }

    [JsonProperty("payment_method_categories")]
    public List<PaymentMethodCategory>? PaymentMethodCategories { get; set; }

    /// <seealso cref="KlarnaCountries"/>
    [JsonProperty("purchase_country")]
    public string? PurchaseCountry { get; set; }

    /// <seealso cref="KlarnaCurrencies"/>
    [JsonProperty("purchase_currency")]
    public string? PurchaseCurrency { get; set; }

    [JsonProperty("shipping_address")]
    public Address? ShippingAddress { get; set; }

    /// <seealso cref="SessionCreateStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <seealso cref="SessionCreateIntent"/>
    [JsonProperty("intent")]
    public string? Intent { get; set; }

    [JsonProperty("step_up_id")]
    public string? StepUpId { get; set; }
}
