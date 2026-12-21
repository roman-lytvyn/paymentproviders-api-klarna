using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class Refund
{
    [JsonProperty("credit_invoice")]
    public bool? CreditInvoice { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("order_lines")]
    public List<OrderLine>? OrderLines { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("refund_id")]
    public string? RefundId { get; set; }

    [JsonProperty("refunded_amount")]
    public long? RefundedAmount { get; set; }

    [JsonProperty("refunded_at")]
    public string? RefundedAt { get; set; }
}
