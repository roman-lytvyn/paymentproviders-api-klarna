using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class MerchantSession
{
    [JsonProperty("client_token")]
    public string? ClientToken { get; set; }

    [JsonProperty("payment_method_categories")]
    public List<PaymentMethodCategory>? PaymentMethodCategories { get; set; }

    [JsonProperty("session_id")]
    public string? SessionId { get; set; }
}
