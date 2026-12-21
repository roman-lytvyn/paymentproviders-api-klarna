using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class PaymentDisputeDetailsBase
{
    [JsonProperty("dispute_amount")]
    public long? DisputeAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <seealso cref="PaymentDisputeDetailsBaseCreatedBy"/>
    [JsonProperty("created_by")]
    public string? CreatedBy { get; set; }

    [JsonProperty("line_items")]
    public List<LineItem>? LineItems { get; set; }

    [JsonProperty("chargeback")]
    public PaymentDisputeDetailsBaseChargeback? Chargeback { get; set; }

    [JsonProperty("fees")]
    public PaymentDisputeDetailsBaseFees? Fees { get; set; }

    [JsonProperty("capture_shipping_info")]
    public List<PaymentDisputeCaptureShippingInfo>? CaptureShippingInfo { get; set; }
}
