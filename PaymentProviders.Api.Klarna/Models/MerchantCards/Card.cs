using Newtonsoft.Json;

namespace PaymentProviders.Api.Klarna.Models;

public class Card
{
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("card_id")]
    public string? CardId { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("pci_data")]
    public string? PciData { get; set; }

    [JsonProperty("iv")]
    public string? Iv { get; set; }

    [JsonProperty("aes_key")]
    public string? AesKey { get; set; }

    [JsonProperty("brand")]
    public string? Brand { get; set; }

    [JsonProperty("holder")]
    public string? Holder { get; set; }
}
