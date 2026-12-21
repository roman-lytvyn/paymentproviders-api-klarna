using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class Order
{
    [JsonProperty("authorized_payment_method")]
    public AuthorizedPaymentMethod? AuthorizedPaymentMethod { get; set; }

    /// <seealso cref="OrderFraudStatus"/>
    [JsonProperty("fraud_status")]
    public string? FraudStatus { get; set; }

    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    [JsonProperty("redirect_url")]
    public string? RedirectUrl { get; set; }
}
