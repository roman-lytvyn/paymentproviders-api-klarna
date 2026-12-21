using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class UpdateMerchantReferences
{
    [JsonProperty("merchant_reference1")]
    public string? MerchantReference1 { get; set; }

    [JsonProperty("merchant_reference2")]
    public string? MerchantReference2 { get; set; }
}
