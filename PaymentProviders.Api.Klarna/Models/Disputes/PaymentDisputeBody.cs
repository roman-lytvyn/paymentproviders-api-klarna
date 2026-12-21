using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeBody
{
    [JsonProperty("payment_dispute_id")]
    public string? PaymentDisputeId { get; set; }

    /// <seealso cref="PaymentDisputeReason"/>
    [JsonProperty("dispute_reason")]
    public string? DisputeReason { get; set; }

    /// <seealso cref="PaymentDisputeBodyState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    [JsonProperty("payment_transaction_id")]
    public string? PaymentTransactionId { get; set; }

    [JsonProperty("payment_account_id")]
    public string? PaymentAccountId { get; set; }

    [JsonProperty("dispute_details")]
    public PaymentDisputeDetailsBase? DisputeDetails { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    [JsonProperty("state_context")]
    public PaymentDisputeBodyStateContext? StateContext { get; set; }

    [JsonProperty("payment_transaction_reference")]
    public string? PaymentTransactionReference { get; set; }

    [JsonProperty("purchase_reference")]
    public string? PurchaseReference { get; set; }

    [JsonProperty("merchant_id")]
    public string? MerchantId { get; set; }

    [JsonProperty("merchant_reference2")]
    public string? MerchantReference2 { get; set; }

    [JsonProperty("capture_id")]
    public string? CaptureId { get; set; }

    [JsonProperty("payment_capture_reference")]
    public string? PaymentCaptureReference { get; set; }

    [JsonProperty("capture_krn")]
    public string? CaptureKrn { get; set; }

    [JsonProperty("payment_capture_id")]
    public string? PaymentCaptureId { get; set; }

    [JsonProperty("product_id")]
    public string? ProductId { get; set; }

    [JsonProperty("payment_account_reference")]
    public string? PaymentAccountReference { get; set; }

    [JsonProperty("partner_account_id")]
    public string? PartnerAccountId { get; set; }

    [JsonProperty("customer_evidences")]
    public List<PaymentDisputeCustomerProvidedEvidence>? CustomerEvidences { get; set; }

    [JsonProperty("configuration")]
    public PaymentDisputeConfiguration? Configuration { get; set; }

    /// <seealso cref="PaymentDisputePreviousState"/>
    [JsonProperty("previous_state")]
    public string? PreviousState { get; set; }

    [JsonProperty("representment")]
    public PaymentDisputeRepresentment? Representment { get; set; }

    [JsonProperty("arbitration")]
    public PaymentDisputeArbitrationDetailsBase? Arbitration { get; set; }
}
