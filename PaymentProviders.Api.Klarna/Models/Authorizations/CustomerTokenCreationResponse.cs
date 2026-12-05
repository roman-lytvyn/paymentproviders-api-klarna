using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class CustomerTokenCreationResponse
{
    [JsonProperty("billing_address")]
    public Address? BillingAddress { get; set; }

    [JsonProperty("customer")]
    public CustomerReadCreateToken? Customer { get; set; }

    [JsonProperty("payment_method_reference")]
    public string? PaymentMethodReference { get; set; }

    [JsonProperty("redirect_url")]
    public string? RedirectUrl { get; set; }

    [JsonProperty("token_id")]
    public string? TokenId { get; set; }
}
