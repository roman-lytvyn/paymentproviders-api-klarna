using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class DirectDebitInformation
{
    [JsonProperty("masked_number")]
    public string? MaskedNumber { get; set; }
}
