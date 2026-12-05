using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class MerchantUrls
{
    [JsonProperty("confirmation")]
    public string? Confirmation { get; set; }

    [JsonProperty("notification")]
    public string? Notification { get; set; }

    [JsonProperty("push")]
    public string? Push { get; set; }

    [JsonProperty("authorization")]
    public string? Authorization { get; set; }

    [JsonProperty("app_return_url")]
    public string? AppReturnUrl { get; set; }
}
