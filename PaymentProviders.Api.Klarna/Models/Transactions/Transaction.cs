using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class Transaction
{
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("capture_id")]
    public string? CaptureId { get; set; }

    [JsonProperty("merchant_reference1")]
    public string? MerchantReference1 { get; set; }

    [JsonProperty("sale_date")]
    public string? SaleDate { get; set; }

    /// <seealso cref="TransactionType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("capture_date")]
    public string? CaptureDate { get; set; }

    [JsonProperty("payment_reference")]
    public string? PaymentReference { get; set; }

    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    [JsonProperty("payout")]
    public string? Payout { get; set; }

    [JsonProperty("refund_id")]
    public string? RefundId { get; set; }

    [JsonProperty("short_order_id")]
    public string? ShortOrderId { get; set; }

    [JsonProperty("merchant_reference2")]
    public string? MerchantReference2 { get; set; }

    [JsonProperty("currency_code")]
    public string? CurrencyCode { get; set; }

    /// <seealso cref="KlarnaCountries"/>
    [JsonProperty("purchase_country")]
    public string? PurchaseCountry { get; set; }

    [JsonProperty("vat_rate")]
    public long? VatRate { get; set; }

    [JsonProperty("vat_amount")]
    public long? VatAmount { get; set; }

    [JsonProperty("shipping_country")]
    public string? ShippingCountry { get; set; }

    [JsonProperty("initial_payment_method_type")]
    public string? InitialPaymentMethodType { get; set; }

    [JsonProperty("initial_payment_method_number_of_installments")]
    public long? InitialPaymentMethodNumberOfInstallments { get; set; }

    [JsonProperty("initial_payment_method_monthly_downpayments")]
    public long? InitialPaymentMethodMonthlyDownpayments { get; set; }

    [JsonProperty("merchant_capture_reference")]
    public string? MerchantCaptureReference { get; set; }

    [JsonProperty("merchant_refund_reference")]
    public string? MerchantRefundReference { get; set; }

    /// <seealso cref="TransactionDetailedType"/>
    [JsonProperty("detailed_type")]
    public string? DetailedType { get; set; }

    [JsonProperty("tax_in_currency_of_registration_country")]
    public long? TaxInCurrencyOfRegistrationCountry { get; set; }

    [JsonProperty("currency_code_of_registration_country")]
    public string? CurrencyCodeOfRegistrationCountry { get; set; }

    [JsonProperty("klarna_comment")]
    public string? KlarnaComment { get; set; }

    [JsonProperty("reversal_reference")]
    public string? ReversalReference { get; set; }
}
