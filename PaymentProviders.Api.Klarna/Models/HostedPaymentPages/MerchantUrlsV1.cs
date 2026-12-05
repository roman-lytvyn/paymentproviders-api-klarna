using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class MerchantUrlsV1
{
    [JsonProperty("back")]
    public string? Back { get; set; }

    [JsonProperty("cancel")]
    public string? Cancel { get; set; }

    [JsonProperty("error")]
    public string? Error { get; set; }

    [JsonProperty("failure")]
    public string? Failure { get; set; }

    [JsonProperty("status_update")]
    public string? StatusUpdate { get; set; }

    [JsonProperty("success")]
    public string? Success { get; set; }
}
