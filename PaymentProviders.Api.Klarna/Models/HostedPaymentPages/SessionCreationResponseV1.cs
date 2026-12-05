using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class SessionCreationResponseV1
{
    [JsonProperty("distribution_module")]
    public DistributionModuleV1? DistributionModule { get; set; }

    [JsonProperty("distribution_url")]
    public string? DistributionUrl { get; set; }

    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    [JsonProperty("manual_identification_check_url")]
    public string? ManualIdentificationCheckUrl { get; set; }

    [JsonProperty("qr_code_url")]
    public string? QrCodeUrl { get; set; }

    [JsonProperty("redirect_url")]
    public string? RedirectUrl { get; set; }

    [JsonProperty("session_id")]
    public string? SessionId { get; set; }

    [JsonProperty("session_url")]
    public string? SessionUrl { get; set; }
}
