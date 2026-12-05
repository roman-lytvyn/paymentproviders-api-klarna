using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class ExtendDueDateRequest
{
    [JsonProperty("number_of_days")]
    public long? NumberOfDays { get; set; }
}
