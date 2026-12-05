using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class OptionDto
{
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("number_of_days")]
    public long? NumberOfDays { get; set; }
}
