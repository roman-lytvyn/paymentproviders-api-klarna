using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class SessionCreationRequestV1
{
    [JsonProperty("merchant_urls")]
    public MerchantUrlsV1? MerchantUrls { get; set; }

    [JsonProperty("options")]
    public OptionsV1? Options { get; set; }

    [JsonProperty("payment_session_url")]
    public string? PaymentSessionUrl { get; set; }

    [JsonProperty("profile_id")]
    public string? ProfileId { get; set; }
}
