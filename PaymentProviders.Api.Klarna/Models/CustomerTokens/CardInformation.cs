using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class CardInformation
{
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    [JsonProperty("expiry_date")]
    public string? ExpiryDate { get; set; }

    [JsonProperty("masked_number")]
    public string? MaskedNumber { get; set; }
}
