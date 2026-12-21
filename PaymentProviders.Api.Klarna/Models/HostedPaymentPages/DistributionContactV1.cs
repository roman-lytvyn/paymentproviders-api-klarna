using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class DistributionContactV1
{
    /// <seealso cref="DistributionContactV1AccessId"/>
    [JsonProperty("access_id")]
    public string? AccessId { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("phone")]
    public string? Phone { get; set; }

    [JsonProperty("phone_country")]
    public string? PhoneCountry { get; set; }
}
